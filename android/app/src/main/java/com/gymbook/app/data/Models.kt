package com.gymbook.app.data

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable

@Serializable
data class LoginRequest(val email: String, val password: String)

@Serializable
data class RegisterRequest(
    val email: String,
    val password: String,
    val fullName: String
)

@Serializable
data class AuthResponse(
    val accessToken: String,
    val userId: Long,
    val email: String,
    val fullName: String
)

@Serializable
data class ErrorResponse(val error: String? = null)

@Serializable
data class RegistrationDto(
    val id: Long,
    val userId: Long,
    val userName: String,
    val userEmail: String,
    val trainingId: Long,
    val trainingName: String,
    val trainerName: String,
    val startsAt: String,
    val createdAt: String
)
