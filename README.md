# Rub Some Dirt In It

![Preview](About/Preview.png)

A RimWorld 1.7 mod that sets how hard good and bad thoughts hit your pawns. The mod settings have one multiplier for positive thoughts and one for negative thoughts, each from 0% to 500%. Both start at 100%, which is the normal game.

- The Needs tab shows the scaled numbers, and they are what the pawn's mood actually uses.
- It applies to every pawn with a mood, including prisoners, guests and raiders.
- Opinions between pawns and the storyteller's mood bonus are unchanged.
- Stacked thoughts are scaled as a group, after the game's own stacking reduction.
- You can add it to or remove it from an existing save.
- [RimHUD](https://steamcommunity.com/sharedfiles/filedetails/?id=1508850027)'s mood tooltip is supported.

Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).

## Building

You need the .NET SDK, version 10 or later.

```bash
./package.sh
```

This compiles the mod and puts a clean copy in `dist/RubSomeDirtInIt`. Copy or link that folder into RimWorld's `Mods` folder.

Always upload to the Steam Workshop from the `dist` copy. RimWorld uploads everything in the mod's folder, so uploading this repository directly would include `.git` and the build files.

## License

[MIT](LICENSE)
