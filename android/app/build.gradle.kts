plugins {
    alias(libs.plugins.android.application)
    alias(libs.plugins.kotlin.compose)
    // Release builds upload their R8 mapping, so crash reports show your code's names: the app's upload key (bu_…, dashboard
    // › Crash reports › Readable crashes) in BEEAPPIE_UPLOAD_KEY.
    alias(libs.plugins.beeappie)
}

android {
    namespace = "com.beeappie.sample"
    compileSdk = 36

    defaultConfig {
        applicationId = "com.beeappie.sample"
        minSdk = 26
        targetSdk = 36
        versionCode = 1
        versionName = "1.0"
        // Your app's test key built in (else pasted at the first launch): ./gradlew :app:installDebug -PbeeappieAppKey=bak_test_…
        buildConfigField("String", "APP_KEY", "\"${findProperty("beeappieAppKey") ?: ""}\"")
    }

    buildFeatures {
        buildConfig = true
        compose = true
    }

    buildTypes {
        // As a store build: shrunk and obfuscated by R8, to check the SDK works there and its crashes can be read back.
        release {
            isMinifyEnabled = true
            isShrinkResources = true
            proguardFiles(getDefaultProguardFile("proguard-android-optimize.txt"))
            // Installable on the emulator without a release key.
            signingConfig = signingConfigs.getByName("debug")
        }
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }
}

dependencies {
    implementation(libs.beeappie)
    implementation(libs.beeappie.ui)
    // Push notifications start once the app has a google-services.json (and the Google services plugin); without one,
    // BeeAppiePush logs that Firebase is not set up and the rest works as usual.
    implementation(libs.beeappie.push)
    implementation(libs.kotlinx.coroutines.android)
    // The sample's own screen is Compose, as BeeAppie's screens are.
    implementation(platform(libs.compose.bom))
    implementation(libs.compose.material3)
    implementation(libs.activity.compose)
}
