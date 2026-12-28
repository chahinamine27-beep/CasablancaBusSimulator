# Casablanca Bus Simulator — How to Build the Android APK From Your Phone (No PC Needed)

This project is pre-configured with **GitHub Actions + GameCI**, which uses free cloud servers to compile Unity 3D projects into a real, installable `.apk` file right from your Android phone's browser.

## Step 1: Create Free Accounts (On Your Phone)
1. Create a free account at **github.com** (use Chrome on your phone).
2. Create a free **Unity Personal** account at **id.unity.com**.

## Step 2: Upload This Project to GitHub
1. Unzip `CasablancaBusSimulator_UnityURP.zip` on your phone (using ZArchiver or your phone's Files app).
2. On GitHub, tap **+** → **New repository** → name it `CasablancaBusSimulator` → tap **Create repository**.
3. Tap **uploading an existing file** and upload all folders (`Assets`, `Packages`, `ProjectSettings`, `.github`) while preserving the folder structure (or push using Termux / GitHub mobile browser).

## Step 3: Add Your Free Unity License Secret
1. Open your GitHub repository → **Settings** → **Secrets and variables** → **Actions** → **New repository secret**.
2. Add three secrets:
   - `UNITY_EMAIL`: your Unity account email
   - `UNITY_PASSWORD`: your Unity account password
   - `UNITY_LICENSE`: your free `.ulf` license text (generated once via GameCI's free `unity-request-activation-file` action at `https://game.ci/docs/github/activation`).

## Step 4: Compile & Download the APK on Your Phone
1. Go to the **Actions** tab in your GitHub repository.
2. Select **Build Casablanca Bus Simulator APK (Cloud - No PC)** → tap **Run workflow**.
3. Wait ~10–15 minutes while GitHub's cloud server compiles the Unity URP project.
4. Once green, scroll to **Artifacts** at the bottom of the workflow run and tap **CasablancaBusSimulator-APK** to download the `.apk` directly to your phone.
5. Tap the downloaded `.apk` file (enable *Install unknown apps* if prompted) and launch **Casablanca Bus Simulator**!

## Next Steps for High-Graphics 3D Art
The starter `CasablancaSceneBuilder.cs` automatically creates a playable blockout scene so the APK compiles immediately. To replace blockouts with high-detail low-poly models (Casabus exterior/interior, Hassan II Mosque, Twin Center, palm trees, and Arabic/French road signs), drop your `.fbx`/`.glb` models and ASTC-compressed PBR textures into `Assets/Models/` and `Assets/Textures/` and push again—GitHub Actions will automatically rebuild a new `.apk`.
