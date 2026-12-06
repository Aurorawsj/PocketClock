plugins {
    id("com.android.application")
    id("org.jetbrains.kotlin.android")
}

android {
    namespace = "com.aurorawsj.pocketclock"
    compileSdk = 34

    defaultConfig {
        applicationId = "com.aurorawsj.pocketclock"
        minSdk = 24
        targetSdk = 34
        versionCode = 101
        versionName = "10.1.0"
    }

    signingConfigs {
        create("release") {
            val keystorePath = System.getenv("RELEASE_KEYSTORE_PATH")
            if (!keystorePath.isNullOrBlank() && file(keystorePath).exists()) {
                storeFile = file(keystorePath)
                storePassword = System.getenv("RELEASE_KEYSTORE_PASSWORD") ?: "pocketclock"
                keyAlias = System.getenv("RELEASE_KEY_ALIAS") ?: "pocketclock"
                keyPassword = System.getenv("RELEASE_KEY_PASSWORD") ?: "pocketclock"
            }
        }
    }

    buildTypes {
        release {
            isMinifyEnabled = false
            isShrinkResources = false
            val releaseSigning = signingConfigs.getByName("release")
            signingConfig = if (releaseSigning.storeFile != null) {
                releaseSigning
            } else {
                signingConfigs.getByName("debug")
            }
        }
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }

    kotlinOptions {
        jvmTarget = "17"
    }
}
