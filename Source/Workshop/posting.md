# Posting to the Steam Workshop

The mod posts its own page. When it is uploaded from the game, `Source/RimRadio/WorkshopPage.cs` sends `steam_page.txt` as the description and `01_rimradio.gif` as the preview image. This replaces any edits made to either on Steam, so make changes in those files.

## Every upload

1. If any images changed, push them to `main` first. Steam loads them from this public repository, through the links in `steam_page.txt`. Keep their names, or update the links. After a push that renames or removes images, upload soon, because the old page on Steam still links to the old names.
2. Start RimWorld through Steam with developer mode on, and with Harmony and RimRadio **enabled**. If the mod isn't running, it can't post the page.
3. Open *Mods*, select RimRadio and upload it. The game sets the title and version tag.
4. Check the page. If the description or the preview image didn't change, look for `[RimRadio]` in the log.

Steam allows 8,000 bytes of description and 1 MB of preview image. `About/Preview.png` is the still version, which the game shows in its mod list.

## Only once

1. RimWorld uploads this whole folder, including the hidden `.git` folder with all history and old art. Move it out. Git keeps working here as before. Files that git ignores are uploaded too, so also move anything private, such as `CLAUDE.md` and `.claude`, out of the folder before each upload.

   ```
   cd RimWorld/Mods/RimRadio
   git init --separate-git-dir="$HOME/RimRadio.git"
   ```

2. On the Steam page, use *Add/Remove Required Items* to add Harmony.
3. Set the visibility to public.

`About/PublishedFileId.txt` ties this folder to the Workshop item. Keep it committed, because updates need it.
