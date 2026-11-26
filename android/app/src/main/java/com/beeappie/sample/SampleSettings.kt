package com.beeappie.sample

import android.content.Context

/**
 * Where the sample reports to (see build.gradle.kts): the production API and your app's own test key, pasted when the sample
 * opens ([SampleKey]) or built in: `./gradlew :app:installDebug -PbeeappieAppKey=bak_test_…`.
 */
object SampleSettings {
    /** A local development build (SampleLocal.kt): never in the public samples. */
    val LOCAL = SampleLocal.ENABLED

    /** The app the sample reports to: the build's key, else the one pasted on this device. Null until the developer gives one. */
    fun appKey(context: Context): String? = BuildConfig.APP_KEY.ifEmpty { null } ?: SampleKey.saved(context)
}

/**
 * The app key the developer pastes when the sample first opens (from the dashboard: their app's settings › Setup › App keys), kept in
 * the sample's own preferences on this device. The same texts in every sample.
 */
object SampleKey {
    const val TITLE = "Connect the sample to your app"
    const val MESSAGE = "Paste your app's test key. In the BeeAppie dashboard: your app's settings (the gear next to its name) › Setup › App keys. It is kept on this device only. Or build it in: ./gradlew :app:installDebug -PbeeappieAppKey=bak_test_… " +
        "\"Add the sample's content to Test\" on the same page gives the sample its leaderboard, achievements and remote config."
    const val PLACEHOLDER = "bak_test_…"

    private fun preferences(context: Context) = context.getSharedPreferences("beeappie-sample", Context.MODE_PRIVATE)

    fun saved(context: Context): String? = preferences(context).getString("appKey", null)?.trim()?.ifEmpty { null }

    /** Why the text is not an app key, or null when it is one. */
    fun check(key: String?): String? {
        val trimmed = key?.trim().orEmpty()
        return when {
            trimmed.isEmpty() -> "Paste the key first."
            trimmed.startsWith("sk_") || trimmed.startsWith("bu_") ->
                "That is a secret server or upload key: never put it in an app. Paste the app's test key (bak_test_…)."
            !trimmed.startsWith("bak_") || trimmed.length < 12 || trimmed.any { it.isWhitespace() } ->
                "That doesn't look like an app key. They start with bak_test_ (or bak_live_)."
            else -> null
        }
    }

    /** Keeps the key on this device. Returns [check]'s message, or null when saved. */
    fun save(context: Context, key: String?): String? {
        check(key)?.let { return it }
        preferences(context).edit().putString("appKey", key!!.trim()).apply()
        return null
    }

    /** The button that forgets a pasted key ([canChange]). */
    const val CHANGE = "Use another key"

    /** After [CHANGE]: BeeAppie started with the old key, so the new one needs the next launch. */
    const val FORGOTTEN = "Key forgotten. Close the sample and open it again to paste another one."

    /**
     * Which key the sample uses and where it came from, for the home page and the self test, e.g.
     * "Test key bak_test_5fb5…5802 · pasted on this device". Null before a key is given.
     */
    fun inUse(context: Context): String? {
        val key = SampleSettings.appKey(context) ?: return null
        val kind = if (key.startsWith("bak_live_")) "Live key" else "Test key"
        val source = when {
            SampleLocal.isDemoKey(key) -> SampleLocal.APP_KEY_SOURCE
            BuildConfig.APP_KEY.isNotEmpty() -> "built in (rebuild to change it)"
            else -> "pasted on this device"
        }
        return "$kind ${short(key)} · $source"
    }

    /** Whether [CHANGE] applies: the key was pasted, not built in. */
    fun canChange(context: Context): Boolean = BuildConfig.APP_KEY.isEmpty() && saved(context) != null

    /** The start and end of a key, enough to match it with the dashboard's. */
    fun short(key: String): String = if (key.length > 21) "${key.take(13)}…${key.takeLast(4)}" else key

    /** Forgets the pasted key: the sample asks again at the next launch. */
    fun forget(context: Context) = preferences(context).edit().remove("appKey").apply()
}

/**
 * Signing in, which needs a token only your backend or a sign-in provider (Google, Firebase…) can make. The samples leave it
 * out (https://beeappie.com/docs/sign-in shows how).
 */
object SampleSignIn {
    const val HOW_TO = "Signing in needs a token from your backend or a sign-in provider (Google, Firebase…), which a sample can't make. " +
        "See https://beeappie.com/docs/sign-in."

    val available get() = SampleLocal.signInAvailable

    fun tokenFor(player: String): String = if (available) SampleLocal.tokenFor(player) else throw IllegalStateException(HOW_TO)
}
