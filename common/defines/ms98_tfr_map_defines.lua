-- Millennium Silence 1998 - Refined TFR Modern Dark Tactical Satellite Map Filter & Zoom Fade Defines
-- Harmonized with custom gfx/FX shaders (pdxmap.shader, pdxwater.shader, constants.fxh, fow.fxh)
NDefines_Graphics.NGraphics.COUNTRY_COLOR_HUE_MODIFIER = 0.0
NDefines_Graphics.NGraphics.COUNTRY_COLOR_SATURATION_MODIFIER = 0.72
NDefines_Graphics.NGraphics.COUNTRY_COLOR_BRIGHTNESS_MODIFIER = 0.84

-- Crisp, tight TFR gradient borders (vivid clean edges without bloated glowing halos)
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_LOW = 4.0
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_HIGH = 15.0
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_COUNTRY_CENTER_THICKNESS = 2.4
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_STATE = 2.6
NDefines_Graphics.NGraphics.BORDER_WIDTH = 1.85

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
NDefines_Graphics.NGraphics.MAP_MODE_TERRAIN_TRANSPARENCY = 0.52

-- 1998 City Map-Icon Tier Scaling (vanilla tiers 0/9/20 map 1-8 dot, 10-19 medium sphere, 20+ large glowing sphere)
NDefines_Graphics.NGraphics.VICTORY_POINT_MAP_ICON_MAX_VICTORY_POINTS_FOR_PERCENT = 30
