-- ====================================================================
-- GymBook — база данных
-- PostgreSQL 18
-- Запуск: создать БД "gymbook" в pgAdmin, открыть Query Tool, выполнить
-- ====================================================================

-- ============ ТАБЛИЦЫ ============

CREATE TABLE users (
    id              BIGSERIAL PRIMARY KEY,
    email           VARCHAR(255) UNIQUE NOT NULL,
    password_hash   TEXT NOT NULL,
    full_name       VARCHAR(200) NOT NULL,
    created_at      TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE trainings (
    id              BIGSERIAL PRIMARY KEY,
    training_name   VARCHAR(200) NOT NULL,
    trainer_name    VARCHAR(200) NOT NULL,
    starts_at       TIMESTAMP NOT NULL,
    created_at      TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE registrations (
    id              BIGSERIAL PRIMARY KEY,
    user_id         BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    training_id     BIGINT NOT NULL REFERENCES trainings(id) ON DELETE CASCADE,
    created_at      TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE(user_id, training_id)
);

-- ============ ТРИГГЕР ============
-- Автоматически устанавливает created_at при создании записи

CREATE OR REPLACE FUNCTION trg_set_registration_time()
RETURNS TRIGGER AS $$
BEGIN
    NEW.created_at := NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER registrations_set_time
BEFORE INSERT ON registrations
FOR EACH ROW
EXECUTE FUNCTION trg_set_registration_time();

-- ============ ХРАНИМАЯ ПРОЦЕДУРА ============
-- Регистрация пользователя на тренировку с проверкой что пользователь и тренировка существуют

CREATE OR REPLACE FUNCTION sp_register_user_to_training(
    p_user_id     BIGINT,
    p_training_id BIGINT
) RETURNS BIGINT AS $$
DECLARE
    v_id BIGINT;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_user_id) THEN
        RAISE EXCEPTION 'Пользователь не найден';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM trainings WHERE id = p_training_id) THEN
        RAISE EXCEPTION 'Тренировка не найдена';
    END IF;
    IF EXISTS (SELECT 1 FROM registrations
               WHERE user_id = p_user_id AND training_id = p_training_id) THEN
        RAISE EXCEPTION 'Пользователь уже записан на эту тренировку';
    END IF;

    INSERT INTO registrations (user_id, training_id)
    VALUES (p_user_id, p_training_id)
    RETURNING id INTO v_id;

    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- ============ ТЕСТОВЫЕ ДАННЫЕ ============
-- Пароли: 'admin123' (BCrypt-хеш)

INSERT INTO users (email, password_hash, full_name) VALUES
('test@test.com', '$2a$11$AyzlbgKlV.X5QvP8ksKzfO8VgF4kQbY8vQ9R5jY3qN.WqLrPwm0qe', 'Тестовый Клиент'),
('ivan@test.com', '$2a$11$AyzlbgKlV.X5QvP8ksKzfO8VgF4kQbY8vQ9R5jY3qN.WqLrPwm0qe', 'Иван Петров');

INSERT INTO trainings (training_name, trainer_name, starts_at) VALUES
('Силовая тренировка', 'Алексей Иванов', NOW() + INTERVAL '1 day'),
('Йога утренняя',      'Мария Петрова',  NOW() + INTERVAL '2 days'),
('Бокс',               'Сергей Кузнецов', NOW() + INTERVAL '3 days');
