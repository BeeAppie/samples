package com.beeappie.sample

/**
 * The sample reports to BeeAppie's production API with your app's own test key: pasted when the sample first opens, or
 * built in with `-PbeeappieAppKey=bak_test_…` (see SampleSettings.kt).
 */
internal object SampleLocal {
    const val ENABLED = false

    fun isDemoKey(key: String) = false

    const val APP_KEY_SOURCE = ""

    /** Null: the SDK's own API, production. */
    fun apiUrl(): String? = null

    /** Signing in needs a token from your backend or a sign-in provider, which a sample can't make (see [SampleSignIn]). */
    val signInAvailable get() = false

    fun tokenFor(player: String): String = throw IllegalStateException(SampleSignIn.HOW_TO)
}
