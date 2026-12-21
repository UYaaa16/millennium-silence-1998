NDefines.NGame.START_DATE = "1998.1.1.12"
NDefines.NGame.END_DATE = "2025.1.1.1"
NDefines.NDiplomacy.TENSION_TIME_SCALE_START_DATE = "1998.1.1.12"
NDefines.NRaids.NUCLEAR_BOMB_PRODUCTION_SCALE = 999999999.0
NDefines.NRaids.THERMONUCLEAR_BOMB_PRODUCTION_SCALE = 999999999.0
NDefines.NBuildings.MAX_SHARED_SLOTS = 64
NDefines.NProduction.MAX_CIV_FACTORIES_PER_LINE = 25
NDefines.NProduction.CAPITAL_SHIP_MAX_NAV_FACTORIES_PER_LINE = 50
NDefines.NProduction.BASE_FACTORY_SPEED_MIL = 2.05
NDefines.NProduction.POWERED_FACTORY_SPEED_MIL = 2.05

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
-- + Balanced local vs. railway-hub supply: shift excess free state supply into higher railway & supply-hub throughput
--   so armies stay well-supplied via rail logistics and 3D supply trains actively run on national railways from 1998.
NDefines.NProduction.INFRA_MAX_CONSTRUCTION_COST_EFFECT = 1.5
NDefines.NMilitary.INFRASTRUCTURE_MOVEMENT_SPEED_IMPACT = -0.017
NDefines.NBuildings.INFRASTRUCTURE_RESOURCE_BONUS = 0.05
NDefines.NSupply.INFRA_TO_SUPPLY = 0.08                        -- 15-level infra cap (0.8 at Lv10, 1.2 at Lv15)
NDefines.NSupply.SUPPLY_FROM_DAMAGED_INFRA = 0.04              -- 50% of INFRA_TO_SUPPLY
NDefines.NSupply.SUPPLY_BASE_MULT = 0.12                       -- modest base province local supply
NDefines.NSupply.VP_TO_SUPPLY_BASE = 0.12                      -- base VP city local supply
NDefines.NSupply.VP_TO_SUPPLY_BONUS_CONVERSION = 0.025         -- scaled for 1998 high-VP cities
NDefines.NSupply.AVAILABLE_MANPOWER_STATE_SUPPLY = 0.05        -- scaled for 1998 3x higher global population
NDefines.NSupply.RAILWAY_BASE_FLOW = 18.0                      -- vanilla 10.0 (abundant rail-delivered supply)
NDefines.NSupply.RAILWAY_FLOW_PER_LEVEL = 7.0                  -- vanilla 5.0  (Lv5 rail delivers up to 53 supply)
NDefines.NSupply.CAPITAL_INITIAL_SUPPLY_FLOW = 6.0             -- vanilla 5.0
NDefines.NSupply.NODE_INITIAL_SUPPLY_FLOW = 4.2                -- vanilla 2.8  (compensates enlarged subdivided map)
NDefines.NSupply.NODE_STARTING_PENALTY_PER_PROVINCE = 0.35     -- vanilla 0.50 (wider hub reach across dense provinces)
NDefines.NSupply.NODE_ADDED_PENALTY_PER_PROVINCE = 0.45        -- vanilla 0.70 (wider hub reach across dense provinces)
NDefines.NSupply.NAVAL_BASE_INITIAL_SUPPLY_FLOW = 4.5          -- vanilla 3.3

-- Stability & War Support range -100% to +100% (neutral point at 0% via dynamic modifiers)
NDefines.NCountry.MIN_STABILITY = -1.0
NDefines.NCountry.MAX_STABILITY = 1.0
NDefines.NCountry.MIN_WAR_SUPPORT = -1.0
NDefines.NCountry.MAX_WAR_SUPPORT = 1.0
NDefines.NCountry.DEFAULT_STABILITY = 0.125
NDefines.NCountry.DEFAULT_WAR_SUPPORT = 0.125

-- Modern rapid manpower mobilization & wartime/peacetime unit reinforcement (3x speed / 1/3 time, 2.5x equipment chunk)
NDefines.NCountry.BASE_MOBILIZATION_SPEED = 0.03                        -- vanilla 0.01 (3x mobilization speed, 1/3 time)
NDefines.NCountry.REINFORCEMENT_MANPOWER_DELIVERY_SPEED = 30.0          -- vanilla 10.0 (3x manpower delivery speed)
NDefines.NCountry.REINFORCEMENT_MANPOWER_CHUNK = 0.3                    -- vanilla 0.1  (3x manpower chunk per delivery)
NDefines.NCountry.REINFORCEMENT_EQUIPMENT_DELIVERY_SPEED = 0.9          -- vanilla 0.3  (3x equipment delivery speed)
NDefines.NCountry.EQUIPMENT_UPGRADE_CHUNK_MAX_SIZE = 25                 -- vanilla 10   (2.5x periodic equipment replacement/upgrade chunk)
NDefines.NCountry.REINFORCEMENT_DELIVERY_SPEED_MIN = 0.8                -- vanilla 0.6  (higher floor on distant/wartime fronts)
NDefines.NMilitary.REINFORCEMENT_REQUEST_MAX_WAITING_DAYS = 5           -- vanilla 14   (~1/3 max waiting days before dispatch)
NDefines.NMilitary.REINFORCEMENT_REQUEST_DAYS_FREQUENCY = 2             -- vanilla 7    (~1/3 days between reinforcement requests)
NDefines.NResistance.GARRISON_MANPOWER_REINFORCEMENT_SPEED = 6000.0     -- vanilla 2000.0 (3x garrison manpower reinforcement)
NDefines.NResistance.GARRISON_EQUIPMENT_DELIVERY_SPEED = 10.0           -- vanilla 4.0  (2.5x garrison equipment reinforcement)
NDefines.NSupply.RAILWAY_DISTANCE_FACTOR_FOR_REINFORCEMENT_SPEED = 0.1  -- vanilla 0.3  (1/3 railway distance time factor)
NDefines.NSupply.TRUCK_DISTANCE_FACTOR_FOR_REINFORCEMENT_SPEED = 0.0033 -- vanilla 0.01 (1/3 truck distance time factor)
NDefines.NSupply.NAVAL_DISTANCE_FACTOR_FOR_REINFORCEMENT_SPEED = 0.027  -- vanilla 0.08 (1/3 naval distance time factor)

-- Modern air wing sizing (40 combat aircraft per wing, 20 strategic bombers per wing)
NDefines.NAir.AIR_WING_AVERAGE_SIZE = 40                        -- vanilla 100 (matches 40-plane combat wing baseline)
NDefines.NAir.ACE_WING_SIZE = 40                                -- vanilla 100 (keeps ace bonus scaling aligned to 40-plane wings)
NDefines.NAir.AIR_SPOTTER_NORMALIZED_AIRWING_SIZE = 40          -- vanilla 100 (full 40-plane wing gives 100% detection efficiency)

-- MS98 AI Division Template Stability (prevent wasteful template churn)
NDefines.NAI.DIVISION_TEMPLATE_DIRECT_MATCH = true
NDefines.NAI.DAYS_BETWEEN_CHECK_BEST_TEMPLATE = 21
NDefines.NAI.UPGRADE_DIVISION_RELUCTANCE = 14
NDefines.NAI.UPGRADES_DEFICIT_LIMIT_DAYS = 90
NDefines.NAI.DESIRE_USE_XP_TO_UPDATE_LAND_TEMPLATE = 1.5

-- Modern active capital-ship patrol & naval dominance AI tuning
NDefines.NNavy.MAX_SHIP_COUNT_FOR_DOMINANCE_PATROL_ROLE_ASSIGNMENT = 28 -- vanilla 15 (allows full Carrier Battle Groups on patrol)
NDefines.NNavy.NAVAL_DOMINANCE_STRIKE_FORCE_FRACTION = 0.00035          -- vanilla 0.0006 (reduces passive port-camping dominance)
NDefines.NNavy.STRIKE_FORCE_ON_BASE_FUEL_COST_FACTOR = 0.35             -- vanilla 0.25 (balanced with active patrols)
NDefines.NNavy.NAVY_REPAIR_BASE_SEARCH_NON_OPERATIONAL_STR = 0.50       -- vanilla 0.65 (keeps capitals fighting instead of retreating at minor damage)

