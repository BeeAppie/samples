pluginManagement {
    repositories {
        google()
        mavenCentral()
        gradlePluginPortal()
        // The Gradle plugin that uploads R8 mappings (com.beeappie).
        maven("https://maven.beeappie.com") { content { includeGroup("com.beeappie") } }
    }
}

dependencyResolutionManagement {
    repositoriesMode.set(RepositoriesMode.FAIL_ON_PROJECT_REPOS)
    repositories {
        google()
        mavenCentral()
        // The BeeAppie SDK: com.beeappie:beeappie, its ready-made screens (beeappie-ui) and push (beeappie-push).
        maven("https://maven.beeappie.com") { content { includeGroup("com.beeappie") } }
    }
}

rootProject.name = "beeappie-sample"
include(":app")
