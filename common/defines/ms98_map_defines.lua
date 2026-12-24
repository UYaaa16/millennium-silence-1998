-- Millennium Silence 1998 - Refined Modern Dark Tactical Satellite Map Filter & Zoom Fade Defines
-- Harmonized with custom gfx/FX shaders (pdxmap.shader, pdxwater.shader, constants.fxh, fow.fxh)
NDefines_Graphics.NGraphics.COUNTRY_COLOR_HUE_MODIFIER = 0.0
NDefines_Graphics.NGraphics.COUNTRY_COLOR_SATURATION_MODIFIER = 0.95
NDefines_Graphics.NGraphics.COUNTRY_COLOR_BRIGHTNESS_MODIFIER = 0.92

-- Crisp, tight modern gradient borders (vivid clean edges without bloated glowing halos)
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_LOW = 5.0
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_HIGH = 24.0
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_COUNTRY_CENTER_THICKNESS = 2.2
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_STATE = 3.2
NDefines_Graphics.NGraphics.BORDER_WIDTH = 1.25

-- Faster country name fade-out when zooming into tactical view (vanilla: 260)
NDefines_Graphics.NGraphics.DRAW_COUNTRY_NAMES_CUTOFF = 520

-- Controlled bloom: warm amber city lights glow crisply without country border blowouts
NDefines_Graphics.NGraphics.BLOOM_WIDTH = 1.25
NDefines_Graphics.NGraphics.BLOOM_SCALE = 0.58
NDefines_Graphics.NGraphics.BRIGHT_THRESHOLD = 0.68
NDefines_Graphics.NGraphics.EMISSIVE_BLOOM_STRENGTH = 1.65

-- Clean dark-satellite contrast without crushing mountain relief to black
NDefines_Graphics.NGraphics.TONE_MAP_MIDDLE_GREY = 0.46
NDefines_Graphics.NGraphics.SUN_INTENSITY = 0.90
NDefines_Graphics.NGraphics.MOON_INTENSITY = 2.40
NDefines_Graphics.NGraphics.MAP_MODE_TERRAIN_TRANSPARENCY = 0.42

-- 1998 City Map-Icon Tier Scaling (vanilla tiers 0/9/20 map 1-8 dot, 10-19 medium sphere, 20+ large glowing sphere)
NDefines_Graphics.NGraphics.VICTORY_POINT_MAP_ICON_MAX_VICTORY_POINTS_FOR_PERCENT = 30

-- Disable visual Fog of War overlay by default across all zoom levels (vanilla: 400 / 350; keep fade_length >= 1.0 to avoid div-by-zero)
NDefines_Graphics.NGraphics.DRAW_FOW_CUTOFF = 0.0
NDefines_Graphics.NGraphics.DRAW_FOW_FADE_LENGTH = 1.0

-- 1:1 China map: modern train length, visibility cutoff, and lively timetable dispatch
NDefines_Graphics.NGraphics.MIN_TRAIN_WAGON_COUNT = 3
NDefines_Graphics.NGraphics.MAX_TRAIN_WAGON_COUNT = 5
NDefines_Graphics.NGraphics.RAILWAY_CAMERA_CUTOFF = 450.0          -- vanilla 300.0 (keep rails & 3D trains visible at tactical zoom)
NDefines_Graphics.NGraphics.TUNNELBANA_TIMETABLE = { 9200, 12000 }  -- same as vanilla: shorter intervals make trains run nose to tail like one endless train

-- Compact railway bridge & track clearance for subdivided provinces (prevents spline folding/twisting on short river crossings)
NDefines_Graphics.NGraphics.RAILWAY_BRIDGE_WIDTH = 2.0            -- vanilla 4.0
NDefines_Graphics.NGraphics.RAILWAY_BRIDGE_LARGE_WIDTH = 2.4      -- vanilla 4.5
NDefines_Graphics.NGraphics.RAILWAY_BRIDGE_GAP_WIDTH = 1.2        -- vanilla 2.4
NDefines_Graphics.NGraphics.RAILWAY_BRIDGE_GAP_LARGE_WIDTH = 1.4  -- vanilla 2.6
NDefines_Graphics.NGraphics.RAILWAY_Y_OFFSET = 0.75               -- vanilla 0.9
NDefines_Graphics.NGraphics.RAILWAY_BRIDGE_Y_OFFSET = 0.55        -- vanilla 0.6
