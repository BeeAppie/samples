package com.beeappie.sample

import android.app.Application
import com.beeappie.BeeAppie
import com.beeappie.push.BeeAppiePush

class SampleApp : Application() {
    override fun onCreate() {
        super.onCreate()
        // Your app's test key: built in, or pasted when the sample first opens (MainActivity's key screen starts it then).
        SampleSettings.appKey(this)?.let { startBeeAppie(it) }
    }

    /** That is the whole integration: the user, sessions and crash capture start automatically. */
    fun startBeeAppie(appKey: String) {
        BeeAppie.start(this, appKey) {
            // Null in the public samples: the SDK's own API, production.
            SampleLocal.apiUrl()?.let { baseUrl = it }
        }
        BeeAppie.onChatConnectionChanged = { connected -> android.util.Log.i("BeeAppieSample", "Chat connected: $connected") }
        BeeAppiePush.start(this)
        BeeAppie.onPushOpened = { push -> android.util.Log.i("BeeAppieSample", "Push opened: conversation ${push.conversationId}, data ${push.data}") }
    }
}
