<img src="assets/icon.png" width="128" alt="Colonel Pike, or the top of him, on a heap of shells">

# Spoils of Gore

On Tuesday, at lunchtime, 111,000,000 shells came down and hardly any went off. It was the weight that ended the war. You are Private Parts, sewn together from whoever was nearest, and the widows across the river want their brass back. So: dig, load the field gun, fire, buy a bigger tool, have somebody else's elbows put on, dig faster.

**[Play it in your browser](https://nearbycoder.github.io/spoils-of-gore/)** or [download it](https://github.com/nearbycoder/spoils-of-gore/releases/latest) for Windows, Mac, Linux or Android.

![Digging shells out of the Mint](site/media/dig.jpg)

- Three crater-sized piles: a million shells, then ten million, then a hundred million, in fourteen calibres. You can see every one, and you can empty all three.
- 360 upgrades in a run of about an hour and a half. In simulated runs something new turned up every 12 to 20 seconds at the median.
- 9 tools, 25 bags, 48 things out of dead men's pockets, and 214 grafts across 19 organs.
- Crows, balloons, dredgers, shafts and wind-up aeroplanes that work while you do.
- A story, told by a severed head with a guilty conscience.
- Cartoon gore, in quantity. One switch in Settings turns all of it into confetti.

Not for children. It would get a Mature or 17+ rating.

## Controls

| | Keyboard and mouse | Controller | Touch |
|---|---|---|---|
| Move, look | WASD, mouse | Sticks | Left thumb, right thumb |
| Dig | Hold left button | Right trigger | Dig |
| Use | E | X | Use |
| Landmine to the gun and back | Q | Y | Mine |
| Grafts, catalogue | Tab, B | Select, D-pad down | Buttons at the top |

## Building it

You need Unity 6000.7.1f1 with the modules for the platforms you want.

```sh
tools/unity.sh Setup.Run           # once: creates the render pipeline, scene and player settings
tools/unity.sh Builder.Mac         # or Windows, Linux, Web, Android, IOS
tools/release.sh Web Android Mac   # several at once, each in its own clone of the project
```

Builds land in `builds/`. Android is signed with a debug key unless `SPOILS_KEYSTORE` and `SPOILS_KEYSTORE_PASS` are set. For iOS, open `builds/ios/xcode` in Xcode and choose your own team.

## How it is made

Nothing here was downloaded except the typefaces. Models, sounds and interface all come from code in this repo.

- **`art/`** builds every model in [Angelo](https://angelo.studio) from Python. `art/build.sh` exports the lot in a few seconds, and `tools/unity.sh Icons.Run` photographs them for the shop.
- **`audio/synth.py`** synthesises all the music and sound with numpy.
- **`game/Assets/Scripts/Core`** is the rules: plain C# with no Unity in it. The pile is a height field with a shell count per cell, so 100 million shells stay exact to the last one.
- **`game/Assets/Scripts/Game`** is everything you see and touch. Shells are drawn individually near you, on the GPU, and as a skin further out.
- **`game/Assets/Shaders`** holds the ink outlines and the flat, banded light.
- **`tools/sim`** plays the whole game in a few seconds and reports how long you wait between upgrades. Run it after changing any number: `tools/sim/run.sh -v`.
- **`tools/qa.sh`** drives a test build from a script and takes screenshots.
- **`tools/web/check.mjs`** plays the web build in headless Chrome, with a mouse or with touch, and checks that it digs, saves and reloads.
- **`site/`** is the website. `tools/pages.sh` publishes it with the web build.

## Credits

Built with Unity and Angelo. The idea of emptying one enormous pile comes from [the video that started this](https://www.youtube.com/watch?v=Z7eKZv9WO68); the world, story, art, sound and code here are original.

MIT licensed. The typefaces keep their own licences.
