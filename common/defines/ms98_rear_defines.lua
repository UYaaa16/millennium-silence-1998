-- rows of guns behind the regiments of a division (.dev/rear/units.py)
NDefines.NMilitary.MAX_REGIMENTAL_SUPPORT_HEIGHT = 2                        -- vanilla 1
NDefines.NMilitary.REGIMENTAL_SUPPORT_REQUIRED_BATTALIONS = { 1, 3 }        -- vanilla { 3 }: battalions a regiment needs for the first and the second row
-- the AI builds regiments of three battalions side by side, so that every regiment has room for guns behind it (vanilla: five deep)
NDefines.NMilitary.AI_BATTALION_BUILD_ORDER = { 1,  4,  7,  10, 13,
												2,  5,  8,  11, 14,
												3,  6,  9,  12, 15,
												16, 17, 18, 19, 20,
												21, 22, 23, 24, 25 }
