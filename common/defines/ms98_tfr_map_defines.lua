-- Millennium Silence 1998 - Refined TFR / TNO Tactical Map Filter & Zoom Fade Defines
-- Balanced matte geopolitical colors (no neon border bloom, clean satellite terrain)
NDefines_Graphics.NGraphics.COUNTRY_COLOR_HUE_MODIFIER = 0.0
NDefines_Graphics.NGraphics.COUNTRY_COLOR_SATURATION_MODIFIER = 0.56
NDefines_Graphics.NGraphics.COUNTRY_COLOR_BRIGHTNESS_MODIFIER = 0.76

-- Crisp, tight TFR/TNO gradient borders (clean edges without bloated glowing halos)
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_LOW = 4.5
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_COUNTRY_HIGH = 17.5
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_COUNTRY_CENTER_THICKNESS = 2.8
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_THICKNESS_STATE = 3.5
NDefines_Graphics.NGraphics.BORDER_WIDTH = 1.65

-- Faster country name fade-out when zooming into tactical view (vanilla: 260)
NDefines_Graphics.NGraphics.DRAW_COUNTRY_NAMES_CUTOFF = 520

-- Controlled bloom: city lights glow warmly, bright country borders NEVER blow out
NDefines_Graphics.NGraphics.BLOOM_WIDTH = 1.15
NDefines_Graphics.NGraphics.BLOOM_SCALE = 0.52
NDefines_Graphics.NGraphics.BRIGHT_THRESHOLD = 0.72
NDefines_Graphics.NGraphics.EMISSIVE_BLOOM_STRENGTH = 1.45

-- Clean dark-satellite contrast without crushing mountain relief to black
NDefines_Graphics.NGraphics.TONE_MAP_MIDDLE_GREY = 0.49
NDefines_Graphics.NGraphics.SUN_INTENSITY = 0.96
NDefines_Graphics.NGraphics.MOON_INTENSITY = 2.60
NDefines_Graphics.NGraphics.MAP_MODE_TERRAIN_TRANSPARENCY = 0.45

-- 1998 City Map-Icon Tier Scaling (vanilla tiers 0/9/20 map 1-8 dot, 10-19 medium sphere, 20+ large glowing sphere)
NDefines_Graphics.NGraphics.VICTORY_POINT_MAP_ICON_MAX_VICTORY_POINTS_FOR_PERCENT = 30
