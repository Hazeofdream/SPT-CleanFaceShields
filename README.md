# Clean Face Shields
No more blurriness, smudginess, or distortion when looking through a face shield.

## **Overview**
Removes the blurriness, smudginess, and distortion effects when looking through a face shield.  It's so clean that you can't even tell when it's flipped down! (look at your inventory to check)

## **Background**
I like face shields - how they look on my character, how they make me feel all warm and protected, how scavs hate it when they cannot head-eyes me anymore with buckshot - but I hate the visual smudginess and blurriness when actually equipping them.  I saw that there were several outdated mods to fix this so I decided to make my own for 3.9.

## **Install**
Extract directly into the SPT folder. The plugin can be located in BepInEx/plugins/.

## **Specifics**
When a visor is flipped down, the game's VisorEffect.SetMask() applies the default Mask, Scratches, BlurMask, and DistortMask textures to the visor material, then swaps in the face shield's own shape mask if it has one. This mod patches a postfix onto SetMask() that clears those textures again, keeping only the shield's shape mask and the glass damage (bullet crack) texture.  I tested with thermal and night vision to ensure that only face shields are affected by this patch. 

Since SPT 5.0 the effect lives in RenderStack's VisorEffect (RenderStackStructure.ImageEffects.VisorEffectStructure), reached through EFT.CameraControl.VisorEffectController; both SetMask() methods are patched. Before 5.0 the mod instead prefixed SetDefault() (method_2() before SPT 4.1) on the old VisorEffect MonoBehaviour, which the game no longer uses.

## **Other Mods**
I recommend using [Quieter Faceshield Breathing](https://hub.sp-tarkov.com/files/file/1937-quieter-faceshield-breathing/) to pair nicely with this mod.  My other mod, [Full Helmet Coverage](https://hub.sp-tarkov.com/files/file/2418-full-helmet-coverage/), is compatible as well if you want to buff all helmets and face shields in general.
