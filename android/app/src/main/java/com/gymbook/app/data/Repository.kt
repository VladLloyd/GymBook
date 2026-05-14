package com.gymbook.app.data

import kotlinx.serialization.json.Json

sealed class ApiResult<out T> {
    data class Success<T>(val data: T) : ApiResult<T>()
    data class Error(val message: String) : ApiResult<Nothing>()
}

class Repository(private val api: ApiService) {

    private val json = Json { ignoreUnknownKeys = true }

    private suspend fun <T : Any> safeCall(block: suspend () -> retrofit2.Response<T>): ApiResult<T> {
        return try {
            val r = block()
            if (r.isSuccessful) {
                val body = r.body()
                if (body != null) ApiResult.Success(body)
                else ApiResult.Error("Пустой ответ сервера")
            } else {
                val errBody = r.errorBody()?.string().orEmpty()
                val parsed = runCatching {
                    json.decodeFromString<ErrorResponse>(errBody)
                }.getOrNull()
                ApiResult.Error(parsed?.error ?: "Ошибка ${r.code()}")
            }
        } catch (e: Exception) {
            ApiResult.Error("Сервер недоступен: ${e.message}")
        }
    }

    private suspend fun safeCallUnit(block: suspend () -> retrofit2.Response<Unit>): ApiResult<Unit> {
        return try {
            val r = block()
            if (r.isSuccessful) {
                ApiResult.Success(Unit)
            } else {
                val errBody = r.errorBody()?.string().orEmpty()
                val parsed = runCatching {
                    json.decodeFromString<ErrorResponse>(errBody)
                }.getOrNull()
                ApiResult.Error(parsed?.error ?: "Ошибка ${r.code()}")
            }
        } catch (e: Exception) {
            ApiResult.Error("Сервер недоступен: ${e.message}")
        }
    }

    suspend fun login(email: String, password: String): ApiResult<AuthResponse> =
        safeCall { api.login(LoginRequest(email, password)) }

    suspend fun register(email: String, password: String, fullName: String): ApiResult<AuthResponse> =
        safeCall { api.register(RegisterRequest(email, password, fullName)) }

    suspend fun getMyRegistrations(): ApiResult<List<RegistrationDto>> =
        safeCall { api.getMyRegistrations() }

    suspend fun deleteRegistration(id: Long): ApiResult<Unit> =
        safeCallUnit { api.deleteRegistration(id) }
}
