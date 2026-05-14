package com.gymbook.app.ui

import androidx.compose.runtime.Composable
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import com.gymbook.app.data.AuthStorage
import com.gymbook.app.data.Repository

@Composable
fun AppNavigation(
    startDestination: String,
    repo: Repository,
    authStorage: AuthStorage
) {
    val nav = rememberNavController()

    NavHost(navController = nav, startDestination = startDestination) {
        composable("auth") {
            AuthScreen(
                repo = repo,
                authStorage = authStorage,
                onSuccess = {
                    nav.navigate("main") {
                        popUpTo("auth") { inclusive = true }
                    }
                }
            )
        }
        composable("main") {
            MainScreen(
                repo = repo,
                onLogout = {
                    nav.navigate("auth") {
                        popUpTo("main") { inclusive = true }
                    }
                },
                authStorage = authStorage
            )
        }
    }
}
