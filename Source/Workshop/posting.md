# Posting to the Steam Workshop

The mod posts its own page. When it is uploaded from the game, `Source/RimRadio/WorkshopPage.cs` sends `steam_page.txt` as the description. This replaces any edits made to the description on Steam, so make changes in `steam_page.txt`.

## Every upload

1. If any images changed, push them to `main` first. Steam loads them from this public repository, through the links in `steam_page.txt`. Keep their names, or update the links. After a push that renames or removes images, upload soon, because the old page on Steam still links to the old names.
2. Start RimWorld through Steam with developer mode on, and with Harmony and RimRadio **enabled**. If the mod isn't running, it can't post the page.
3. Open *Mods*, select RimRadio and upload it. The game sets the title, version tag and `About/Preview.png`.
4. Check the page. If the description didn't change, look for `[RimRadio]` in the log.

Steam allows 8,000 bytes of description.

## Only once

1. RimWorld uploads this whole folder, including the hidden `.git` folder with all history and old art. Move it out. Git keeps working here as before.

   ```
   cd RimWorld/Mods/RimRadio
   git init --separate-git-dir="$HOME/RimRadio.git"
   ```

2. On the Steam page, use *Add/Remove Required Items* to add Harmony.
3. Set the visibility to public.

`About/PublishedFileId.txt` ties this folder to the Workshop item. Keep it committed, because updates need it.
