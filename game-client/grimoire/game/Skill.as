package grimoire.game
{
    import grimoire.Root;

    // The player's skills and the auras on the player or their target.
    public class Skill
    {
        // #region Fields

        public static var skillRange:String = "";
        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function returns the milliseconds until all four attack skills are ready, 0 when they are.
        public static function allSkillsAvailable():int
        {
            return Math.max(skillReady(game.world.actions.active[1]), skillReady(game.world.actions.active[2]), skillReady(game.world.actions.active[3]), skillReady(game.world.actions.active[4]));
        }

        // This function returns the milliseconds until the skill at index is ready, 0 when it is.
        public static function isSkillReady(index:String):int
        {
            return skillReady(game.world.actions.active[parseInt(index)]);
        }

        // This function returns whether the skill at index is off cooldown.
        public static function isSkillAvailable(index:String):String
        {
            return (skillAvailability(game.world.actions.active[parseInt(index)])) ? Root.trueString : Root.falseString;
        }

        // This function uses the skill at index on the target, or on the player for self and friendly skills, when it
        // is ready, affordable and unlocked.
        public static function skillAction(index:String):void
        {
            var skill:Object = game.world.actions.active[parseInt(index)];
            var skillLock:* = game.ui.mcInterface.actBar.getChildByName(("i" + (parseInt(index) + 1))).actObj.skillLock;
            var tgt:* = null;
            if (game.world.myAvatar.target == game.world.myAvatar)
            {
                game.world.myAvatar.target = null;
                return;
            }
            if ((skill.tgt == "s") || (skill.tgt == "f"))
            {
                tgt = game.world.myAvatar.target;
                game.world.myAvatar.target = game.world.myAvatar;
            }
            if ((game.world.myAvatar.target != null) && (game.world.myAvatar.target.dataLeaf.intHP > 0))
            {
                game.world.approachTarget();
                if (skillAvailability(skill) && (game.world.myAvatar.dataLeaf.intMP >= skill.mp) && skill.isOK && (skillLock == null || !skillLock))
                {
                    game.world.testAction(skill);
                }
            }
            if ((skill.tgt == "s") || (skill.tgt == "f"))
            {
                game.world.myAvatar.target = tgt;
            }
        }

        // This function keeps the six skills' original ranges in skillRange, separated by semicolons.
        public static function getRange():void
        {
            var i:int = 0;
            skillRange = "";
            while (i < 6)
            {
                skillRange = skillRange + game.world.actions.active[i].range + ";";
                i++;
            }
        }

        // This function returns whether the named aura is on the player ("Self") or on their target.
        public static function isAuraActive(target:String, auraName:String):String
        {
            var aLeaf:Object = getAuras(target);
            var aura:Object;
            var bool:String = Root.falseString;
            for each (aura in aLeaf)
            {
                if (aura.nam.toLowerCase() == auraName.toLowerCase())
                {
                    bool = Root.trueString;
                    break;
                }
            }
            return bool;
        }

        // This function returns whether the named aura is active with the given text value.
        public static function isAuraWithStrValActive(target:String, auraName:String, auraValue:String):String
        {
            var aLeaf:Object = getAuras(target);
            var aura:Object;
            var bool:String = Root.falseString;
            for each (aura in aLeaf)
            {
                if ((aura.nam.toLowerCase() == auraName.toLowerCase()) && ((aura.val == null) || (aura.val == "undefined") || (aura.val == "")))
                {
                    bool = Root.falseString;
                    break;
                }
                if ((aura.nam.toLowerCase() == auraName.toLowerCase()) && (aura.val.toLowerCase() == auraValue.toLowerCase()))
                {
                    bool = Root.trueString;
                    break;
                }
            }
            return bool;
        }

        // This function returns whether the named aura's value is Greater, Less or Equal to auraValue. Both are compared
        // as numbers, since comparing toFixed strings made 9 greater than 10.
        public static function auraComparison(target:String, comp:String, auraName:String, auraValue:int):String
        {
            var aLeaf:Object = getAuras(target);
            var aura:Object;
            var value:Number;
            var bool:String = Root.falseString;
            for each (aura in aLeaf)
            {
                if (aura.nam.toLowerCase() == auraName.toLowerCase())
                {
                    if ((aura.val == null) || (aura.val == "undefined") || (aura.val == ""))
                    {
                        bool = Root.falseString;
                        break;
                    }
                    value = Number(Number(aura.val).toFixed(0));
                    if ((comp == "Greater") && (value > auraValue))
                    {
                        bool = Root.trueString;
                        break;
                    }
                    else if ((comp == "Less") && (value < auraValue))
                    {
                        bool = Root.trueString;
                        break;
                    }
                    else if ((comp == "Equal") && (value == auraValue))
                    {
                        bool = Root.trueString;
                        break;
                    }
                }
            }
            return bool;
        }

        // This function returns whether a skill is off its cooldown (haste included) and the global cooldown.
        private static function skillAvailability(skill:*):Boolean
        {
            var cooldown:int;
            var now:Number = new Date().getTime();
            var hasteFactor:Number = (1 - Math.min(Math.max(game.world.myAvatar.dataLeaf.sta.$tha, -1), 0.5));
            if (skill.auto)
            {
                if (game.world.autoActionTimer.running)
                {
                    return false;
                }
                return true;
            }
            if ((now - game.world.GCDTS) < game.world.GCD)
            {
                return false;
            }
            if (skill.OldCD != null)
            {
                cooldown = Math.round((skill.OldCD * hasteFactor));
            }
            else
            {
                cooldown = Math.round((skill.cd * hasteFactor));
            }
            if ((now - skill.ts) >= cooldown)
            {
                delete skill.OldCD;
                return true;
            }
            return false;
        }

        // This function returns the milliseconds until a skill is ready, the longer of its cooldown and the global one.
        private static function skillReady(skill:*):int
        {
            var cooldown:Number = NaN;
            var now:Number = new Date().getTime();
            var hasteFactor:Number = (1 - Math.min(Math.max(game.world.myAvatar.dataLeaf.sta.$tha, -1), 0.5));
            if (skill.OldCD != null)
            {
                cooldown = Math.round((skill.OldCD * hasteFactor));
                delete skill.OldCD;
            }
            else
            {
                cooldown = Math.round((skill.cd * hasteFactor));
            }
            var globalLeft:Number = (game.world.GCD - (now - game.world.GCDTS));
            if (globalLeft < 0)
            {
                globalLeft = 0;
            }
            var skillLeft:Number = (cooldown - (now - skill.ts));
            if (skillLeft < 0)
            {
                skillLeft = 0;
            }
            return Math.max(globalLeft, skillLeft);
        }

        // This function returns the auras on the player ("Self") or on their target, or null when there is none.
        private static function getAuras(target:String):Object
        {
            var avatar:* = game.world.myAvatar;
            var owner:* = (avatar == null) ? null : ((target == "Self") ? avatar : avatar.target);
            return (owner == null) ? null : owner.dataLeaf.auras;
        }

        // #endregion
    }
}
