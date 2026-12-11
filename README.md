# The Boutique Window
The Boutique Window is an AR-based mobile application that seeks to bring together digital consumer engagement with in-store retail conversion for the heritage brands of Singapore. Developed by Thong Wan and Xavier and taking inspiration from the rich history of music at Swee Lee, the application seeks to redefine how heritage brands relate to the current generation of lifestyles.

# Website Links:
1. Swee Lee Official Website: https://www.sweelee.com.sg/pages/about?srsltid=AYCX9vJvpRMwJMXe7Uggl7mE1S7AZ3rdQHYKxChESRWBmcx8gAQpQGsh

2. Link of the Github Page: https://github.com/ThongWan1706/The-Boutique-Window

3. Link of the Github page for the website: https://github.com/ThongWan1706/The-Boutique-Window-Websiite

4. Google Firebase link: https://console.firebase.google.com/project/the-boutique-window/overview


# Design Process

During the design phase, we thought of 3 core ideas that would bring our AR game to life:


1. **Interactive AR Store Front Designing**: Players create an individual AR store front by designing it with the help of realistic models of musical and lifestyle goods of popular brands.

2. **Posting Photos for Foot Traffic**: Players post photos of their designed AR stores to get exclusive promotional codes in order to merge the online experience with offline one by attracting people to their stores.

3. **Data-Based Holiday Gift Bunches**: Traditional retail is all about item-by-item listing. With the help of player activity in pairing items and creating photo layouts, the brand manager obtains data to create holiday gift bunches that convert better than individual items.

# Target Audiences

During the brainstorming phase, we thought of 3 target audiences that would potentially play our AR game:

1. **Music schools and other Educational Facilities**: Educators searching for ways to buy instruments in bulk to be used by students or in need of backup equipment for classes and studios.

2. **Bands and Musical Artists**: Professional musicians in search of upgrading, replacing, or adding to their studio and live performance musical instruments.

3. **Individual Consumers**: Music enthusiasts and shoppers who wish to explore and buy musical instruments and accessories.

# Features

The existing features and structure of the pages for The Boutique Window includes:

## Existing Features
### 1. Login Page

- Starting at the login page, it includes:
  - Email textfield which requires the user to enter their email
  - Password textfield which requires the user to enter their password
  - A Forget Password button which allows the user to reset their password
  - A Sign Up button where it allows new users to create account within the AR game
  - A login button where it allows the user to play the game

### 2. Sign Up Page

- For the Sign page, it includes:
  - Email textfield which requires the user to enter their email
  - Password textfield which requires the user to enter their password 
  - A Sign Up button where it allows new users to create account within the AR game
  - A cancel button where it returns the user back to the login page

### 3. User Profile Page

- For this page, it would only appear after the user is done entering their email and password in the Sign Up page
- For the User Profile page, it includes:
  - Name textfield which requires the user to enter their preffered username in the AR game
  - Birthday textfield which requires the user to enter their birthday (in the form of dd-mm-yyyy)
  - 3 avatar selection for the user to choose
  - A cancel button where it returns the user back to the Sign Up page
  - A confirm button where it will finalise the process of creating a new account, which then will lead the user into the AR game

### 4. Gameplay scene

- For this scene, it would only appear either after login as an existing user or after signing up a new accouont in the game
- For the gameplay scene, it includes:
  - A greeting prompt which informs the players what to do in the game
  - A Create button (a button with a cube icon) where it allows the player to choose the items that they want to placed into the shop
  - An Option button just in case the player want to visualize the surface or facing bugs during the game (Tested the game, it should be relatively stable)
  - A delete button (a button with the bin icon)  where the player can remove the item in the shop after selecting the item they want to remove
  - A camera button where it allows the player to take a screenshot of their decorated shop
  - A shopping cart button where it will lead the player to see the "history" of their shop setup
  - After taking the first 3 pictures using the camera in the game, a pop-up message will appear on the screen showing special promo codes. The players will be able to use for discounts from the retail stores of Swee Lee.
  - A sign out button where it allows the user to log out from the game, which will lead them back to the main login page.

### 5. Shopping Cart Page

- For this page, it would only appear when the player clicked the shopping button
- For this page, it includes:
  - A cart item rows which contains:
    - A toggle button
    - The image where the player took the picture of the shop
    - The setup name
    - The lists of items that are in the scene
    - A delete button if the player wants to remove the row
  - A checkout button where it allows the player to submit their preference shop design and bundlle to the shop
  - A promo codes button where the player can check new redeem promo codes
  - A return button where it leads the player back to the game scene

# Technologies Used
The languages that is used for this AR game project will be C# while having the game operate in Unity.
The setting up of account and access for the web is Google Firebase which are used to store the upcoming order list and user accounts.

# Gameplay

The games allows players to design and curate their own 3D AR music store in real time. Here are the steps:

1. The player will start up the app by seeing the login page.
2. If the player were to be an existing player for the app or they created their account in our website, they can simple type in their email and password
3. For this testing, the player can use this info (fictional) to login, which it will directly lead to the game scene [Email: justin@gmail.com, Password: 23456789]
4. If the player were to be a new player, they can proceed to click onto the Sign Up text, which it will lead them to the Sign Up page.
5. Once the player is in the Sign Up page, it will require them to enter their email and password. A pop up message will show out wherever an error occured such as "Please enter a proper email address", "Please enter at least 8 characters password" and more. The player can also click onto the Cancel button which it will return to the Login Page.
6. After entering a new email and password, it will lead to the User Profile page, where it requires the user to enter their in game name, birthday and letting them choose an avatar. A pop up message will show out wherever an error occured such as "Invalid date format!" for birthday dates as our expected format of date is "dd-MM-yyyy"
7. After everything is done, click onto the Submit button and it will lead to the game scene. The player can also click onto the Cancel button which it will lead to the Sign Up page.
8. Once the player is in the game scene, a greeting prompt will come out which shows how the game work. The player can then click the continue button to close the prompt.
9. After that, the player would have to scan a Swee Lee poster in order to let the shop appear (Poster picture: https://github.com/ThongWan1706/The-Boutique-Window/blob/main/Assets/SweeLeePoster.jpg)
10. After scanning the poster, the shop prefab will appear above the poster, the player can zoom in and out the shop for resizing, or swipe left or right to turn the shop.
11. To add in decorations and instruments, the player can click onto the button that has a cube in it, which will open up the list of items that they can placed inside the shop.
12. In the menu, a filter button is also available for players to quickly find the instrument they want to place into the shop.
13. After selecting an item, the player can simply tap the shop, and the item will spawn in the shop. Same with the rezing and rotating of the shop, the items can do the same as well with addition with their own VFXs and sounds. Repeat the same steps until the player is done decorating their own shop.
14. When the player is done decorating the shop, they can click onto the camera button to take a snapshot of their shop. The player will be able to obtain 3 promo codes where they are able to use for discounts from the retail stores of Swee Lee after taking the first 3 pictures.
15. If the player want to remove an item in the shop, they can simple click onto the item, and a delete button will appear at the bottom right corner.
16. If the player wants to clear up the whole shop, they can go the options button which is located at the top right corner of the screen, a dropdown will come out, then click onto "Remove all objects".
17. After taking as much photos as they want, the player can proceed to see their wishlist by clicking the Shopping Cart button.
18. In the Cart page, it will showcase the cart item rows that shows the details of the screenshot and setup name, the player can also delete the row by clicking the delete button that is located at the right side of the row.
19. The player can then select the wishlists that they would like to submit by clicking on the toggle button that is located at the left side of the row.
20. After selecting the rows, the player can then proceed to checkout, and a thank you message will appear to thanks the player for submitting their wishlist for the business for references. It also shows the promo codes that they redeemed and words of encouragements for the customers to have a chance tp drop by to the physical shop.
21. The player can coninue to decorate/redecorate their shop by clicking on the return button.
22. If the player were to sign out from the game, they can simply click the Sign out button that is located closed to the option button, which will log them out and return page to the Login Page.

# Key Controls

### For desktop (In Unity Editor):
- WASD key: Move around
- Mouse: Look around the surrounding, clicking of items and able to intetact with the UI (e.g Cart button, create button, delete button etc)
- Left & Right Bracket key: To rotate the spawned shop prefab 
- Plus (+) & Minus (-) key: To increase or decrease the size of the spawned shop prefab
- Tab Key: To switch the shop focus. It controls automatically default to the shop closest to the camera. However if multiple shops are spawned in view, press Tab to toggle control between them and decorate each shop independently.

### For mobile device:
- One-Finger Swipe: Drag across the screen to rotate the spawned AR shop.
- Pinch / Stretch: Pinch two fingers together or pull them apart to resize the spawned shop and the items in the shop.
- Single Tap: Tap screen buttons with one finger to select objects, navigating menus and interaction with UI buttons.
- One-Finger Drag: Touch and drag to place an item across the screen to reposition it within the active shop.

# Platforms/hardware required

### For Unity Editor (to run testing in Unity)

- Unity Version: Unity 6 (Unity 6.3 LTS)

- Graphics API: DirectX 12 (<DX12>)

- Build Target Platform: Android Module

- Development Hardware: Windows OS Desktop / Laptop Computer

- Game scene screen size: Recommend to run Aspect Ration Potrait [Width: 13 Height:20]

<h3>Target Hardware & Mobile Runtime (Android)</h3>

- Platform: Android

- Target Mobile Operating System: Android 7.0 (API Level 24) or higher (ARCore supported)

- Tested Hardware Device: Samsung Galaxy Tab A8 10.5" Wi-Fi (SM-X200) 
(Link for the device: https://www.samsung.com/uk/business/tablets/galaxy-tab-a/galaxy-tab-a8-wifi-sm-x200nzaeeua/)

# Game Cheats, Hacks & Answer Keys

- There are no formal cheats or hacks since the game is self-paced with no win/loss conditions. 

- **Fast Promo Code Claim:** However, if the player want to claim all **3 promotional codes** immediately, they can bypass the decoration phase entirely by taking 3 photos in a row using the in-game camera icon.

# Limitations & Bugs

Throughout this project our team meet a few limitations & bugs while developing the game.

## Limitations

- The game is not really flexible and responsive for all mobile screens as we mainly run the test with an Android Ipad [Unfortunately both of us are IOS users]. The UI buttons may not be in the same position if the game is going to run in the phone.

- The game can only can run in Android devices. We did planned to deploy the game in IOS but it can be time consuming as it has to follow a lot of rules. Rules such as have to deploy the game in iMac while our desktop is running with Windows and have to passby IOS strong security systmes for the installation of the app can be very troublesome, hence we have no chance but to give up that plan and focus more on improvement of the game.
  
- The items prefabs we thought the interaction would be the same like the shop prefab, which can be resize and rotate by the player. However after testing, we realised the item prefabs only able to be resize. The item prefabs can't be rotated.

- For the shopping cart item list, the text of the items (as the list get longer), the text may overlapped with the delete button.

## Bugs

- In the Unity Editor, the scene will spawn multiple shop prefabs in the scene wherever they scan more than one poster in sight. However while running the Android app, they only able to spawn one shop at a time.

- During the gameplay, when the player is done placing the items in the shop and proceed to take a picture of the shop, the prefab that the player last placed into the shop will somehow will be duplicated and spawned in the shop. It's a small issue but can be resolved easily by just clicking onto the extra prefab then click onto the delete button to remove it. 

# External Assets

### 3D models & Prefabs

- Low Poly Instrument Sets: https://assetstore.unity.com/packages/3d/props/low-poly-musical-instruments-196081

- Paintings: https://assetstore.unity.com/packages/package/368242

- Cashier Table: https://sketchfab.com/3d-models/store-cashier-table-f4a287c102db400a85f5ac510d871970

- Cash Register: https://sketchfab.com/3d-models/super-mario-3d-world-nsp-xci-rom-af6911fe5d5541be8ef3f89bac628337

- Flower pot: https://sketchfab.com/3d-models/flowers-in-pink-vase-bc524d74402c4977be4ad4c5fa50e322

- Papers: https://sketchfab.com/3d-models/papers-envelopes-303f54d7a6e84aad9af3f341c2fa4ad7

### Audios

- Piano: https://pixabay.com/sound-effects/musical-piano-f-508249/ 

- Drums: https://pixabay.com/sound-effects/musical-comedy-drums-259684/

- Violin: https://pixabay.com/sound-effects/musical-violin-phrase-marina-short-99956/

- Guitar: https://pixabay.com/sound-effects/musical-guitar-f-strum-508252/

- Cello:https://pixabay.com/sound-effects/musical-cello-355430/
  
- Trumpet: https://pixabay.com/sound-effects/musical-loud-fanfare-trumpet-effect-04-412050/
  
- Saxophone: https://pixabay.com/sound-effects/musical-saxophone-410197/
  
- BGM: https://pixabay.com/sound-effects/musical-late-jazz-piano-pure-62449/
  
- Electric Guitar:https://pixabay.com/sound-effects/musical-017628-strummed-electric-guitar-chords-55201/

### Images & Textures

- Wooden Floor Texture: https://www.shutterstock.com/image-vector/wood-planks-texture-background-parquet-flooring-435982342?dd_referrer=https%3A%2F%2Fgemini.google.com%2F

- Wall Texture: https://www.istockphoto.com/photo/gray-abstract-texture-for-background-gm454935441-30489318

- Avatar 1 (Man Avatar): https://www.shutterstock.com/image-vector/young-man-listen-music-on-headphones-1643304373

- Avatar 2 (Woman Avatar): https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT4wqkPxkdERpr77_j6TXQC759MS9d6iRHZMQKWrUrmd4IcJyhVK0oH1d0&s=10

- Avatar 3 (Dog Avatar): https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSbd3_A7DR-RoHFWFXB2UImuNRzHf4CwIZFta15HN5O7Qqs9OU-zCavfHow&s=10

- Swee Lee poster: https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR2bVjrPVEy1-ZQewAyvgjrbQfaRs-ykQdDpeXrQL2DUJz6UXz6fSX-ZqE-&s=10


### VFXs

- Music Notes VFXs: https://assetstore.unity.com/packages/package/105933
  
