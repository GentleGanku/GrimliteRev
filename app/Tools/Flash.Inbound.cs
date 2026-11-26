using AxShockwaveFlashObjects;
using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Networking;
using Grimoire.UI;
using Grimoire.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Xml.Linq;

namespace Grimoire.Tools
{
    public partial class Flash
    {
        #region Fields

        private const string PextPrefix = "<invoke name=\"pext\"";

        #endregion

        #region Methods

        /// <summary>
        /// Handles the calls the bridge SWF makes into C#. For <c>getBackgroundIndex</c>, -1 keeps the game's own
        /// backgrounds (Official Default, and always under Camouflage) and 0 and up are the bridge's own
        /// (<see cref="Root.BackgroundIndex"/>). <c>getAnonymousMode</c> answers with the bridge's Root.trueString or
        /// falseString, which are "True" and "False" with their quotes. <c>loginScreen</c> says whether the Log-in or
        /// Server Selection screen is up, for Private Mode. <c>getServerPings</c> returns the startup pings for the Server
        /// Selection screen's Ping Indicator. <c>loadError</c> arrives when the game version or
        /// the game SWF can't be downloaded, which otherwise leaves the client on the loading screen with no message.
        /// <c>chatCommand</c> returns whether the line is a bot command, so the bridge keeps it from the game.
        /// <c>pext</c> (every extension response, sent again as JSON) is returned from before parsing: nothing here
        /// handles it, and the game waits on each call.
        /// </summary>
        public static void ProcessFlashCall(object sender, _IShockwaveFlashEvents_FlashCallEvent e)
        {
            if (e.request.StartsWith(PextPrefix, StringComparison.Ordinal))
            {
                return;
            }
            XElement xElement = XElement.Parse(e.request);
            string callName = xElement.Attribute("name")?.Value;
            string callArgs = xElement.Element("arguments")?.Value;
            if (callName == null)
            {
                return;
            }
            if (!(callName == "progress"))
            {
                if (callName == "modifyServers")
                {
                    Root.Instance.Client.SetReturnValue("<string>" + ModifyServerList(callArgs.Trim()) + "</string>");
                }
                if (callName == "getBackgroundIndex")
                {
                    Root.Instance.Client.SetReturnValue($"<number>{Root.Instance.BackgroundIndex}</number>");
                }
                if (callName == "getAnonymousMode")
                {
                    Root.Instance.Client.SetReturnValue(Botting.OptionsManager.AnonymousMode ? "<string>\"True\"</string>" : "<string>\"False\"</string>");
                }
                if (callName == "getServerPings")
                {
                    Root.Instance.Client.SetReturnValue("<string>" + System.Security.SecurityElement.Escape(ServerDirectory.PingsJson(!Root.Instance.camouflageToolStripMenuItem.Checked)) + "</string>");
                }
                if (callName == "loginScreen")
                {
                    Root.Instance.SetLoginScreenShown(callArgs == "true");
                }
                if (callName == "chatCommand")
                {
                    Root.Instance.Client.SetReturnValue(ChatCommand.IsCommand(callArgs ?? "") ? "<true/>" : "<false/>");
                }
                if (callName == "loadError")
                {
                    ErrorReporter.Report("loading the game", new Exception(callArgs));
                }
                Proxy.Instance.LogPackets(callName, callArgs);
            }
            else
            {
                SwfLoadProgress?.Invoke(int.TryParse(callArgs, out int progress) ? progress : 0);
            }
        }

        public static void CallHandler(object sender, _IShockwaveFlashEvents_FlashCallEvent e)
        {
            XElement el = XElement.Parse(e.request);
            string name = el.Attribute("name").Value;
            object[] args = el.Elements().Select(x => FromFlashXml(x)).ToArray();
            FlashCall?.Invoke(flash, name, args);
        }

        private static string ModifyServerList(string response)
        {
            if (response.StartsWith("{\"login\"") && response.EndsWith("}"))
            {
                return ServersFromJson(response);
            }
            return response;
        }

        private static string ServersFromJson(String json)
        {
            JObject packet = (JObject)JObject.Parse(json);
            JObject login = (JObject)packet["login"];
            JArray servers = (JArray)packet["servers"];
            login["iAge"] = 99;

            Server[] parsedServers = servers.OfType<JObject>().Select(Server.FromJson).ToArray();
            ServerDirectory.CopyPings(parsedServers);
            BotManager.Instance.OnServersLoaded(parsedServers);
            ParseAvatarDatas(login);
            return packet.ToString(Newtonsoft.Json.Formatting.None);
        }

        private static void ParseAvatarDatas(JObject loginResponse)
        {
            Player.Username = loginResponse["unm"].ToString();
            Player.CharUserID = ParseInt(loginResponse["userid"]);
        }

        // Server-list and login fields come from the game; a missing or non-numeric one reads as 0 instead of breaking the list.
        private static int ParseInt(JToken value)
        {
            return int.TryParse(value?.ToString(), out int result) ? result : 0;
        }

        #endregion
    }
}
