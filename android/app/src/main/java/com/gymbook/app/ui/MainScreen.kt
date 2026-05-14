package com.gymbook.app.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.AccountCircle
import androidx.compose.material.icons.filled.List
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gymbook.app.data.ApiResult
import com.gymbook.app.data.AuthStorage
import com.gymbook.app.data.RegistrationDto
import com.gymbook.app.data.Repository
import kotlinx.coroutines.launch
import java.text.SimpleDateFormat
import java.util.Locale
import java.util.TimeZone

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun MainScreen(
    repo: Repository,
    onLogout: () -> Unit,
    authStorage: AuthStorage
) {
    var selectedTab by remember { mutableIntStateOf(0) }
    var email by remember { mutableStateOf("") }
    var fullName by remember { mutableStateOf("") }

    LaunchedEffect(Unit) {
        email = authStorage.getEmail() ?: ""
        fullName = authStorage.getFullName() ?: ""
    }

    Scaffold(
        containerColor = Color.White,
        bottomBar = {
            NavigationBar(containerColor = Color.White) {
                NavigationBarItem(
                    selected = selectedTab == 0,
                    onClick = { selectedTab = 0 },
                    icon = { Icon(Icons.Filled.List, contentDescription = null) },
                    label = { Text("Мои записи") },
                    colors = NavigationBarItemDefaults.colors(
                        selectedIconColor = Color(0xFF0066FF),
                        selectedTextColor = Color(0xFF0066FF),
                        indicatorColor = Color(0xFFE6F0FF)
                    )
                )
                NavigationBarItem(
                    selected = selectedTab == 1,
                    onClick = { selectedTab = 1 },
                    icon = { Icon(Icons.Filled.AccountCircle, contentDescription = null) },
                    label = { Text("Аккаунт") },
                    colors = NavigationBarItemDefaults.colors(
                        selectedIconColor = Color(0xFF0066FF),
                        selectedTextColor = Color(0xFF0066FF),
                        indicatorColor = Color(0xFFE6F0FF)
                    )
                )
            }
        }
    ) { padding ->
        Box(modifier = Modifier
            .fillMaxSize()
            .padding(padding)
        ) {
            when (selectedTab) {
                0 -> MyRegistrationsTab(repo = repo)
                1 -> AccountTab(
                    email = email,
                    fullName = fullName,
                    onLogout = {
                        // Чистим хранилище и переходим на экран входа
                        val scope = kotlinx.coroutines.MainScope()
                        scope.launch {
                            authStorage.clear()
                            onLogout()
                        }
                    }
                )
            }
        }
    }
}

@Composable
private fun MyRegistrationsTab(repo: Repository) {
    var isLoading by remember { mutableStateOf(true) }
    var errorText by remember { mutableStateOf<String?>(null) }
    val items = remember { mutableStateListOf<RegistrationDto>() }
    val scope = rememberCoroutineScope()

    suspend fun load() {
        isLoading = true
        errorText = null
        when (val r = repo.getMyRegistrations()) {
            is ApiResult.Success -> {
                items.clear()
                items.addAll(r.data)
            }
            is ApiResult.Error -> errorText = r.message
        }
        isLoading = false
    }

    LaunchedEffect(Unit) { load() }

    Column(modifier = Modifier
        .fillMaxSize()
        .padding(16.dp)
    ) {
        Text(
            text = "Мои записи",
            fontSize = 24.sp,
            fontWeight = FontWeight.Bold,
            color = Color(0xFF222222)
        )
        Spacer(Modifier.height(16.dp))

        when {
            isLoading -> {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = Color(0xFF0066FF))
                }
            }
            errorText != null -> {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    Column(horizontalAlignment = Alignment.CenterHorizontally) {
                        Text(errorText!!, color = Color(0xFFDC3545))
                        Spacer(Modifier.height(12.dp))
                        Button(
                            onClick = { scope.launch { load() } },
                            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF0066FF))
                        ) {
                            Text("Повторить")
                        }
                    }
                }
            }
            items.isEmpty() -> {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    Text(
                        "У вас пока нет записей.\nМенеджер запишет вас в зале.",
                        color = Color(0xFF666666)
                    )
                }
            }
            else -> {
                LazyColumn(verticalArrangement = Arrangement.spacedBy(12.dp)) {
                    items(items, key = { it.id }) { reg ->
                        RegistrationCard(
                            reg = reg,
                            onAttended = {
                                scope.launch {
                                    when (val r = repo.deleteRegistration(reg.id)) {
                                        is ApiResult.Success -> load()
                                        is ApiResult.Error -> errorText = r.message
                                    }
                                }
                            }
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun RegistrationCard(reg: RegistrationDto, onAttended: () -> Unit) {
    Column(
        modifier = Modifier
            .fillMaxWidth()
            .clip(RoundedCornerShape(8.dp))
            .background(Color(0xFFF7F7F7))
            .padding(16.dp)
    ) {
        Text(
            text = reg.trainingName,
            fontSize = 17.sp,
            fontWeight = FontWeight.SemiBold,
            color = Color(0xFF222222)
        )
        Spacer(Modifier.height(4.dp))
        Text(
            text = "Тренер: ${reg.trainerName}",
            fontSize = 14.sp,
            color = Color(0xFF666666)
        )
        Spacer(Modifier.height(2.dp))
        Text(
            text = formatDate(reg.startsAt),
            fontSize = 14.sp,
            color = Color(0xFF0066FF)
        )
        Spacer(Modifier.height(12.dp))
        Button(
            onClick = onAttended,
            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF0066FF)),
            modifier = Modifier.fillMaxWidth()
        ) {
            Text("Сходил")
        }
    }
}

@Composable
private fun AccountTab(email: String, fullName: String, onLogout: () -> Unit) {
    Column(modifier = Modifier
        .fillMaxSize()
        .padding(24.dp)
    ) {
        Text(
            text = "Аккаунт",
            fontSize = 24.sp,
            fontWeight = FontWeight.Bold,
            color = Color(0xFF222222)
        )
        Spacer(Modifier.height(32.dp))

        Text("ФИО", fontSize = 13.sp, color = Color(0xFF666666))
        Text(fullName.ifEmpty { "—" }, fontSize = 18.sp, color = Color(0xFF222222))
        Spacer(Modifier.height(20.dp))

        Text("Email", fontSize = 13.sp, color = Color(0xFF666666))
        Text(email.ifEmpty { "—" }, fontSize = 18.sp, color = Color(0xFF222222))

        Spacer(Modifier.weight(1f))

        OutlinedButton(
            onClick = onLogout,
            modifier = Modifier
                .fillMaxWidth()
                .height(50.dp),
            colors = ButtonDefaults.outlinedButtonColors(contentColor = Color(0xFFDC3545))
        ) {
            Text("Выйти из аккаунта", fontSize = 15.sp)
        }
    }
}

private fun formatDate(iso: String): String {
    return try {
        val fmtIn = SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss", Locale.getDefault()).apply {
            timeZone = TimeZone.getDefault()
        }
        // Иногда API возвращает с долями секунд "2026-05-15T18:30:00.123456"
        val cleaned = iso.substringBefore('.')
        val date = fmtIn.parse(cleaned) ?: return iso
        val fmtOut = SimpleDateFormat("d MMMM, HH:mm", Locale("ru"))
        fmtOut.format(date)
    } catch (e: Exception) {
        iso
    }
}
