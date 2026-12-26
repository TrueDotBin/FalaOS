# FalaOS

FalaOS is a PSP-inspired operating system created in Cosmos gen3.

## Features

- XrossMediaBar interface (categories, items)
- Persistent configuration
- A wave wallpaper
- ext2 filesystem (mounted to `/fala`)

## What's planned

- [ ] ELF launcher via Cosmos.Executable.Elf
- [ ] Theme support

## Notes

- All icons are designed by me in Figma to prevent any legal issues with Sony.
- The name came from the Polish word "fala", which translates to "wave"
- Icons and fonts are extracted from embedded resources on first boot to `/fala/assets/`. Drop your own PNG/TTF there to override them; missing files fall back to the embedded copy.


## Screenshots

<p>
    <img src="screenshots/Home.png" alt="Home Screen" width="400">
    <img src="screenshots/Settings.png" alt="System Settings" width="400">
    <img src="screenshots/About.png" alt="About" width="400">
</p>

## License

This project is licensed under the [BSD-3 Clause License](LICENSE)