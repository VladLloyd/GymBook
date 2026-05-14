package com.gymbook.app

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.runtime.*
import androidx.compose.ui.graphics.Color
import com.gymbook.app.data.AuthStorage
import com.gymbook.app.data.Repository
import com.gymbook.app.data.RetrofitProvider
import com.gymbook.app.ui.AppNavigation
import kotlinx.coroutines.launch

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val authStorage = AuthStorage(applicationContext)
        val api = RetrofitProvider.create(authStorage)
        val repo = Repository(api)

        setContent {
            MaterialTheme(colorScheme = androidx.compose.material3.lightColorScheme(
                primary = Color(0xFF0066FF),
                background = Color.White,
                surface = Color.White
            )) {
                Surface(color = Color.White) {
                    var startRoute by remember { mutableStateOf<String?>(null) }

                    LaunchedEffect(Unit) {
                        launch {
                            val token = authStorage.getToken()
                            startRoute = if (token.isNullOrEmpty()) "auth" else "main"
                        }
                    }

                    val route = startRoute
                    if (route != null) {
                        AppNavigation(
                            startDestination = route,
                            repo = repo,
                            authStorage = authStorage
                        )
                    }
                }
            }
        }
    }
}
