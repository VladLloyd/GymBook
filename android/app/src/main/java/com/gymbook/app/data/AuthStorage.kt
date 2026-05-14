package com.gymbook.app.data

import android.content.Context
import androidx.datastore.preferences.core.edit
import androidx.datastore.preferences.core.stringPreferencesKey
import androidx.datastore.preferences.preferencesDataStore
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.flow.map

private val Context.dataStore by preferencesDataStore("gymbook_prefs")

class AuthStorage(private val context: Context) {
    companion object {
        private val TOKEN = stringPreferencesKey("token")
        private val EMAIL = stringPreferencesKey("email")
        private val FULL_NAME = stringPreferencesKey("full_name")
        private val USER_ID = stringPreferencesKey("user_id")
    }

    suspend fun getToken(): String? =
        context.dataStore.data.map { it[TOKEN] }.first()

    suspend fun getEmail(): String? =
        context.dataStore.data.map { it[EMAIL] }.first()

    suspend fun getFullName(): String? =
        context.dataStore.data.map { it[FULL_NAME] }.first()

    suspend fun save(token: String, email: String, fullName: String, userId: Long) {
        context.dataStore.edit {
            it[TOKEN] = token
            it[EMAIL] = email
            it[FULL_NAME] = fullName
            it[USER_ID] = userId.toString()
        }
    }

    suspend fun clear() {
        context.dataStore.edit { it.clear() }
    }
}
