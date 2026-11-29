<h1>The Boutique Window</h1>
The Boutique Window is an AR-based mobile application that seeks to bring together digital consumer engagement with in-store retail conversion for the heritage brands of Singapore. Developed by Thong Wan and Xavier and taking inspiration from the rich history of music at Swee Lee, the application seeks to redefine how heritage brands relate to the current generation of lifestyles.

<h1>Website Links:</h1>
1. Swee Lee Website: https://www.sweelee.com.sg/pages/about?srsltid=AYCX9vJvpRMwJMXe7Uggl7mE1S7AZ3rdQHYKxChESRWBmcx8gAQpQGsh

2. Link of the Github Page: https://github.com/ThongWan1706/The-Boutique-Window

3. Link of the website: TBC

4. Google Firebase link: TBC


<h1>Design Process</h1>

During the design phase, we thought of 3 core ideas that would bring our AR game to life:

1. Interactive AR Storefront Customization: The players get to create and design their own store through the use of real brands' musical instruments and lifestyle objects.

2. Photo Posting for Foot Traffic: The players take photos of their personalized storefronts and are rewarded with promo codes which help them bring the crowd to the physical stores.

3. Data-driven Bundle Intelligence: Brand Managers can learn about players' decoration preferences through the analysis of their decor style, object placement, and photo composition choices. Whereas in conventional retail the primary focus is on item listings, players' decisions offer valuable reference data when it comes to creating high-converting bundles for special occasions.

<h1>Features</h1>

The existing features and structure of the pages for The Boutique Window includes:

<h2>Existing Features</h2>
1. Login Page

- Starting at the login page, it includes:
  - Email textfield which requires the user to enter their email
  - Password textfield which requires the user to enter their password
  - A Forget Password button which allows the user to reset their password
  - A Sign Up button where it allows new users to create account within the AR game
  - A login button where it allows the user to play the game

2. Sign Up Page

- For the Sign page, it includes:
  - Email textfield which requires the user to enter their email
  - Password textfield which requires the user to enter their password 
  - A Sign Up button where it allows new users to create account within the AR game
  - A cancel button where it returns the user back to the login page

3. User Profile Page

- For this page, it would only appear after the user is done entering their email and password in the Sign Up page
- For the User Profile page, it includes:
  - Name textfield which requires the user to enter their preffered username in the AR game
  - Birthday textfield which requires the user to enter their birthday (in the form of dd-mm-yyyy)
  - 3 avatar selection for the user to choose
  - A cancel button where it returns the user back to the Sign Up page
  - A confirm button where it will finalise the process of creating a new account, which then will lead the user into the AR game

4. Gameplay scene

- For this scene, it would only appear either after login as an existing user or after signing up a new accouont in the game
- For the gameplay scene, it includes:
  - TBC

<h1>Technologies Used</h1>
The languages that is used for this project will be HTML, CSS and C#.
The setting up of account and access for the web is Google Firebase which are used to store the upcoming order list and user accounts.

<h1>Gameplay</h1>
The game lets player...

<h1>Key Controls</h1>

For desktop:

[Disclaimer: due to the shop scale is 1, once the camera detected the poster, it will overlap with the simulation room in Unity Editor. To play around the shop, you can adjust the shop scale in the XR origin attached script]

- WASD key: Move around
- Mouse: Look around the surrounding, clicking of items and able to intetact with the UI (e.g Cart button, create button, delete button etc)
- Middle mouse button: To increase/decrease the size of the items in the shop

For mobile device:
- TBC

<h1>Game View</h1>

For desktop: Full HD (1920x1080) is recommended when playing

For mobile device: TBC

<h1>Limitations & Bugs</h1>
Throughout this project our team meet a few limitations and some bugs while developing the game.

<h2>Limitations</h2>

- After entering the game scene, we planned to remove the Greeting Prompt where the Unity gave the AR template in default. However after we hid the Greeting prompt, the Create button was either not functioning (if we were to make it visible in the UI for the start) or not even appearing on the UI.

- If the user were to place a painting for example on the wall, in default it should look straight on the wall, but it turns out to be a bit tilted. However it can be easily solved by dragging the item onto the floor then back to the wall, then the item will return to the original way of being placed onto the wall.
- 
- Firebase tbc


<h2>Bugs</h2>

- Due to the overlapping of colliders, sometimes when we want to shift one item away, there would be a % where it will interact with another item, and the item would glitch out the shop

- Firebase tbc


<h1>External Assets</h1>

<h3>3D models & Prefabs</h3>

- Low Poly Instrument Sets: https://assetstore.unity.com/packages/3d/props/low-poly-musical-instruments-196081

- Paintings: https://assetstore.unity.com/packages/package/368242

- Cashier Table: https://sketchfab.com/3d-models/store-cashier-table-f4a287c102db400a85f5ac510d871970

- Cash Register: https://sketchfab.com/3d-models/super-mario-3d-world-nsp-xci-rom-af6911fe5d5541be8ef3f89bac628337

- Flower pot: https://sketchfab.com/3d-models/flowers-in-pink-vase-bc524d74402c4977be4ad4c5fa50e322

- Papers: https://sketchfab.com/3d-models/papers-envelopes-303f54d7a6e84aad9af3f341c2fa4ad7

<h3>Audios</h3>

- Piano: https://pixabay.com/sound-effects/musical-piano-f-508249/ 

- Drums: https://pixabay.com/sound-effects/musical-comedy-drums-259684/

- Violin: https://pixabay.com/sound-effects/musical-violin-phrase-marina-short-99956/

- Guitar: https://pixabay.com/sound-effects/musical-guitar-f-strum-508252/

- Cello:https://pixabay.com/sound-effects/musical-cello-355430/
  
- Trumpet: https://pixabay.com/sound-effects/musical-loud-fanfare-trumpet-effect-04-412050/
  
- Saxophone: https://pixabay.com/sound-effects/musical-saxophone-410197/
  
- BGM: https://pixabay.com/sound-effects/musical-late-jazz-piano-pure-62449/
  
- Electric Guitar:https://pixabay.com/sound-effects/musical-017628-strummed-electric-guitar-chords-55201/

<h3>Images & Textures</h3>

- Wooden Floor Texture: https://www.shutterstock.com/image-vector/wood-planks-texture-background-parquet-flooring-435982342?dd_referrer=https%3A%2F%2Fgemini.google.com%2F

- Wall Texture: https://www.istockphoto.com/photo/gray-abstract-texture-for-background-gm454935441-30489318

- Avatar 1 (Man Avatar): https://www.shutterstock.com/image-vector/young-man-listen-music-on-headphones-1643304373

- Avatar 2 (Woman Avatar): https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT4wqkPxkdERpr77_j6TXQC759MS9d6iRHZMQKWrUrmd4IcJyhVK0oH1d0&s=10

- Avatar 3 (Dog Avatar): https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSbd3_A7DR-RoHFWFXB2UImuNRzHf4CwIZFta15HN5O7Qqs9OU-zCavfHow&s=10


<h3>VFXs</h3>

- Music Notes VFXs: https://assetstore.unity.com/packages/package/105933
  
