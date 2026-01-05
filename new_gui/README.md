# New GUI Overview
For the most part, this is a re-implementation of the Infineon GUI originally shipped with the repo on GitHub. Since that project is using Winforms,
 and I'm running on a Macbook Air - cue the migration to a Blazor-based app. Plus, Blazor allows me to do some JS-interop development and get more familiar with webpage dev strategies. Using the first release of .NET 10 as the target so I also get some experience loading that up. The compiler is nicer than .NET 8 and earlier.

 There are a couple of new things I'll be trying out, including new views and libraries for different visuals. Not sure how those will turn out. Also, I'll be fixing all of the coding techniques used (like `int` return codes) that are puzzling at best. I mean honestly, what? This was developed for .NET 6, quit using C-ism's from the 80s.

## Targetted improvements

Some things I intend to do with respect to both the new GUI and the firmware on the device -
  - Add support for data output over HS USB, not just the USB-UART emulated connection from the KitProg cable (will probably require two USB cables since KitProg is essential for debug)
  - Support the configuration of radar captures, including other modes:
    - Multiple ADCs for angle-of-arrival (AoA)
    - Mixed chirp patterns and ramp rates
    - Saved profile configuration
  - Correlate radar detections with camera image contouring (either on-chip via outputted data or in this program)
  - Integrate messaging with RPI-5 application to handle outputs for FRC Team robot (another repo)