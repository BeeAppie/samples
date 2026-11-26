package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import com.beeappie.BeeAppie
import com.beeappie.push.BeeAppiePush
import com.beeappie.sample.FeatureContext
import com.beeappie.sample.Honey
import com.beeappie.sample.Ink
import com.beeappie.sample.Tap

// BeeAppiePush.start in SampleApp sets push up; the sample asks for the permission here, as an app would at a good moment.
@Composable
fun ColumnScope.PushPage(context: FeatureContext) {
    Tap("Allow notifications", Honey, Ink) {
        BeeAppiePush.requestPermission(context.activity)
        context.log("Asked for the notification permission")
    }
    // Saved on the device and the server, the token kept; Profile and privacy has the same switch.
    context.Plain("Turn notifications off / on") {
        val allowed = BeeAppie.setPushNotificationsEnabled(!BeeAppie.pushNotificationsEnabled.value)
        when {
            !BeeAppie.pushNotificationsEnabled.value -> "Notifications turned off"
            allowed -> "Notifications turned on"
            else -> "Notifications on, but the phone blocks them (${BeeAppie.pushPermission.value})"
        }
    }
}
