NDefines.NGame.START_DATE = "1998.1.1.12"
NDefines.NGame.END_DATE = "2025.1.1.1"
NDefines.NDiplomacy.TENSION_TIME_SCALE_START_DATE = "1998.1.1.12"
NDefines.NRaids.NUCLEAR_BOMB_PRODUCTION_SCALE = 999999999.0
NDefines.NRaids.THERMONUCLEAR_BOMB_PRODUCTION_SCALE = 999999999.0
NDefines.NBuildings.MAX_SHARED_SLOTS = 64
NDefines.NProduction.CAPITAL_SHIP_MAX_NAV_FACTORIES_PER_LINE = 50
NDefines.NProduction.BASE_FACTORY_SPEED_MIL = 2.25
NDefines.NProduction.POWERED_FACTORY_SPEED_MIL = 2.25

-- Aggressive mobile warfare & anti-trench AI tuning
NDefines.NAI.AGGRESSIVENESS_CHECK_BASE = 0.85
NDefines.NAI.AGGRESSIVENESS_BONUS_FOR_FRONTS_THAT_ARE_ON_HIGH_AGGRESSIVENESS = -0.6
NDefines.NAI.AGGRESSIVENESS_CHECK_CAREFUL = 0.30
NDefines.NAI.AGGRESSIVENESS_CHECK_PARTLY_FORTIFIED = 1.1
NDefines.NAI.AGGRESSIVENESS_CHECK_PARTLY_FORTIFIED_WEAK_POINTS = 0.45
NDefines.NAI.ATTACK_HEAVILY_DEFENDED_LIMIT = 0.20
NDefines.NAI.SCARY_LEVEL_AVERAGE_DEFENSE = -1.2
NDefines.NAI.CANCEL_COMBAT_DISADVANTAGE_RATIO = 2.2
NDefines.NAI.MIN_PLAN_VALUE_TO_MICRO_INACTIVE = 0.05
NDefines.NAI.PLAN_ACTIVATION_SUPERIORITY_AGGRO = 0.65
NDefines.NAI.ENTRENCHMENT_WEIGHT = 0.5
NDefines.NAI.FRONT_EVAL_PERCENT_TO_ASSIST_ALLY_FRONT = 0.85

-- Multi-axis amphibious invasion pacing & beachhead reinforcement
NDefines.NNavy.NAVAL_INVASION_PREPARE_DAYS = 25
NDefines.NAI.INVASION_COASTAL_PROVS_PER_ORDER = 10
NDefines.NAI.MAX_UNIT_RATIO_FOR_INVASIONS = 0.6
NDefines.NAI.MIN_INVASION_PLAN_VALUE_TO_EXECUTE = 0.10
NDefines.NAI.MIN_INVASION_ORG_FACTOR_TO_EXECUTE = 0.30
NDefines.NAI.FAILED_INVASION_AVOID_DURATION = 20
NDefines.NAI.NAVAL_INVADED_AREA_PRIO_MULT = 2.0

-- Land & air combat pacing, armor deflection, and attrition tuning
NDefines.NMilitary.LAND_COMBAT_STR_DICE_SIZE = 2                   -- nr of damage dice (used by ground to ground)
NDefines.NMilitary.LAND_COMBAT_ORG_DICE_SIZE = 3                   -- nr of damage dice (used by ground to ground)
NDefines.NMilitary.LAND_COMBAT_STR_ARMOR_ON_SOFT_DICE_SIZE = 1     -- extra damage dice if our armor outclasses enemy
NDefines.NMilitary.LAND_COMBAT_ORG_ARMOR_ON_SOFT_DICE_SIZE = 3     -- extra damage dice if our armor outclasses enemy
NDefines.NMilitary.LAND_AIR_COMBAT_STR_DICE_SIZE = 1               -- nr of damage dice (used by air to ground)
NDefines.NMilitary.LAND_AIR_COMBAT_ORG_DICE_SIZE = 3               -- nr of damage dice (used by air to ground)
NDefines.NMilitary.LAND_COMBAT_STR_DAMAGE_MODIFIER = 0.060         -- global damage modifier... but some equipment is returned at end of battles see : EQUIPMENT_COMBAT_LOSS_FACTOR
NDefines.NMilitary.LAND_COMBAT_ORG_DAMAGE_MODIFIER = 0.033         -- global damage modifier
NDefines.NMilitary.LAND_AIR_COMBAT_STR_DAMAGE_MODIFIER = 0.025     -- air global strength damage modifier
NDefines.NMilitary.LAND_AIR_COMBAT_ORG_DAMAGE_MODIFIER = 0.025     -- air global organization damage modifier
NDefines.NMilitary.LAND_AIR_COMBAT_MAX_PLANES_PER_ENEMY_WIDTH = 3  -- how many CAS/TAC can enter a combat depending on enemy width there
NDefines.NMilitary.LAND_COMBAT_STR_ARMOR_DEFLECTION_FACTOR = 0.75  -- damage taken is multiplied by this when armor outclasses enemy piercing (lower = more reduction; vanilla 0.5)
NDefines.NMilitary.LAND_COMBAT_ORG_ARMOR_DEFLECTION_FACTOR = 0.75  -- damage taken is multiplied by this when armor outclasses enemy piercing (lower = more reduction; vanilla 0.5)
NDefines.NMilitary.LAND_COMBAT_COLLATERAL_FORT_FACTOR = 0.005      -- Factor to scale collateral damage to forts with.
NDefines.NMilitary.LAND_COMBAT_COLLATERAL_INFRA_FACTOR = 0.0022    -- Factor to scale collateral damage to infra with.
NDefines.NMilitary.LAND_COMBAT_FORT_DAMAGE_CHANCE = 5              -- chance to get a hit to damage on forts. (out of 100)
NDefines.NMilitary.ATTRITION_DAMAGE_ORG = 0.08                     -- damage from attrition to Organisation
NDefines.NMilitary.ATTRITION_EQUIPMENT_LOSS_CHANCE = 0.005         -- Chance for loosing equipment when suffer attrition. Scaled up the stronger attrition is. Then scaled down by equipment reliability.

-- Modern ASW & anti-submarine-spam tuning
NDefines.NNavy.SUB_DETECTION_CHANCE_BASE = 12
NDefines.NNavy.SPOTTING_MULTIPLIER_FOR_SUB = 1.5
NDefines.NNavy.SUBMARINE_REVEAL_DETECTION_MULTIPLIER = 0.12
NDefines.NNavy.SUBMARINE_REVEAL_TORPEDO_FIRING_DETECTION_MULTIPLIER = 1.8

-- Command cap: 24 -> 36 divisions per army (corps commander / field marshal)
NDefines.NMilitary.CORPS_COMMANDER_DIVISIONS_CAP = 36
NDefines.NMilitary.FIELD_MARSHAL_DIVISIONS_CAP = 36

-- 15-level infrastructure overhaul (+10% construction speed per level, max +150%)
NDefines.NProduction.INFRA_MAX_CONSTRUCTION_COST_EFFECT = 1.5
NDefines.NMilitary.INFRASTRUCTURE_MOVEMENT_SPEED_IMPACT = -0.017
NDefines.NBuildings.INFRASTRUCTURE_RESOURCE_BONUS = 0.05
NDefines.NSupply.INFRA_TO_SUPPLY = 0.1
NDefines.NSupply.SUPPLY_FROM_DAMAGED_INFRA = 0.05
