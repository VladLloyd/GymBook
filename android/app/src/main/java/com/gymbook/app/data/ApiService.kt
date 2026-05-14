package com.gymbook.app.data

import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.DELETE
import retrofit2.http.GET
import retrofit2.http.POST
import retrofit2.http.Path

interface ApiService {

    @POST("auth/register")
    suspend fun register(@Body req: RegisterRequest): Response<AuthResponse>

    @POST("auth/login")
    suspend fun login(@Body req: LoginRequest): Response<AuthResponse>

    @GET("registrations/my")
    suspend fun getMyRegistrations(): Response<List<RegistrationDto>>

    @DELETE("registrations/{id}")
    suspend fun deleteRegistration(@Path("id") id: Long): Response<Unit>
}
