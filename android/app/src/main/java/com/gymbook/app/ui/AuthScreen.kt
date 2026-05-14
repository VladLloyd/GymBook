package com.gymbook.app.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gymbook.app.data.ApiResult
import com.gymbook.app.data.AuthStorage
import com.gymbook.app.data.Repository
import kotlinx.coroutines.launch

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun AuthScreen(
    repo: Repository,
    authStorage: AuthStorage,
    onSuccess: () -> Unit
) {
    var isLogin by remember { mutableStateOf(true) }
    var email by remember { mutableStateOf("") }
    var password by remember { mutableStateOf("") }
    var fullName by remember { mutableStateOf("") }
    var isLoading by remember { mutableStateOf(false) }
    var errorText by remember { mutableStateOf<String?>(null) }

    val scope = rememberCoroutineScope()

    Column(
        modifier = Modifier
            .fillMaxSize()
            .padding(24.dp),
        verticalArrangement = Arrangement.Center
    ) {
        Text(
            text = "GymBook",
            fontSize = 32.sp,
            fontWeight = FontWeight.Bold,
            color = Color(0xFF0066FF)
        )
        Spacer(Modifier.height(8.dp))
        Text(
            text = if (isLogin) "Вход в аккаунт" else "Регистрация",
            fontSize = 16.sp,
            color = Color(0xFF666666)
        )
        Spacer(Modifier.height(32.dp))

        if (!isLogin) {
            OutlinedTextField(
                value = fullName,
                onValueChange = { fullName = it },
                label = { Text("ФИО") },
                singleLine = true,
                modifier = Modifier.fillMaxWidth()
            )
            Spacer(Modifier.height(12.dp))
        }

        OutlinedTextField(
            value = email,
            onValueChange = { email = it },
            label = { Text("Email") },
            singleLine = true,
            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Email),
            modifier = Modifier.fillMaxWidth()
        )
        Spacer(Modifier.height(12.dp))
        OutlinedTextField(
            value = password,
            onValueChange = { password = it },
            label = { Text("Пароль") },
            singleLine = true,
            visualTransformation = PasswordVisualTransformation(),
            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password),
            modifier = Modifier.fillMaxWidth()
        )

        errorText?.let {
            Spacer(Modifier.height(12.dp))
            Text(it, color = Color(0xFFDC3545), fontSize = 14.sp)
        }

        Spacer(Modifier.height(24.dp))

        Button(
            onClick = {
                errorText = null
                isLoading = true
                scope.launch {
                    val result = if (isLogin)
                        repo.login(email.trim(), password)
                    else
                        repo.register(email.trim(), password, fullName.trim())

                    isLoading = false
                    when (result) {
                        is ApiResult.Success -> {
                            authStorage.save(
                                token = result.data.accessToken,
                                email = result.data.email,
                                fullName = result.data.fullName,
                                userId = result.data.userId
                            )
                            onSuccess()
                        }
                        is ApiResult.Error -> errorText = result.message
                    }
                }
            },
            enabled = !isLoading &&
                    email.isNotBlank() &&
                    password.isNotBlank() &&
                    (isLogin || fullName.isNotBlank()),
            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF0066FF)),
            modifier = Modifier
                .fillMaxWidth()
                .height(50.dp)
        ) {
            if (isLoading) {
                CircularProgressIndicator(
                    color = Color.White,
                    modifier = Modifier.size(20.dp),
                    strokeWidth = 2.dp
                )
            } else {
                Text(if (isLogin) "Войти" else "Зарегистрироваться", fontSize = 15.sp)
            }
        }

        Spacer(Modifier.height(16.dp))
        TextButton(
            onClick = {
                isLogin = !isLogin
                errorText = null
            },
            modifier = Modifier.align(Alignment.CenterHorizontally)
        ) {
            Text(
                text = if (isLogin) "Нет аккаунта? Регистрация"
                else "Уже есть аккаунт? Войти",
                color = Color(0xFF0066FF)
            )
        }
    }
}
