USE severino;

SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS refresh_tokens;
DROP TABLE IF EXISTS admin_logs;
DROP TABLE IF EXISTS notifications;
DROP TABLE IF EXISTS reviews;
DROP TABLE IF EXISTS disputes;
DROP TABLE IF EXISTS payment_splits;
DROP TABLE IF EXISTS payments;
DROP TABLE IF EXISTS appointments;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS provider_services;
DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS addresses;
DROP TABLE IF EXISTS providers;
DROP TABLE IF EXISTS clients;
DROP TABLE IF EXISTS users;

DROP TABLE IF EXISTS admin_logs;
DROP TABLE IF EXISTS notificacoes;
DROP TABLE IF EXISTS avaliacoes;
DROP TABLE IF EXISTS disputas;
DROP TABLE IF EXISTS splits_pagamento;
DROP TABLE IF EXISTS pagamentos;
DROP TABLE IF EXISTS agendamentos;
DROP TABLE IF EXISTS pedidos;
DROP TABLE IF EXISTS servicos_oferecidos;
DROP TABLE IF EXISTS categorias_servico;
DROP TABLE IF EXISTS enderecos;
DROP TABLE IF EXISTS prestadores;
DROP TABLE IF EXISTS clientes;
DROP TABLE IF EXISTS refresh_tokens;
DROP TABLE IF EXISTS config;
DROP TABLE IF EXISTS usuarios;

SET FOREIGN_KEY_CHECKS = 1;
CREATE DATABASE IF NOT EXISTS severino
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE severino;

CREATE TABLE IF NOT EXISTS users (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL,
    phone VARCHAR(20) NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'Active',
    last_login_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_users_email (email),
    KEY ix_users_role_status (role, status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS clients (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id BIGINT UNSIGNED NOT NULL,
    tax_id VARCHAR(14) NULL,
    birth_date DATE NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_clients_user (user_id),
    UNIQUE KEY uq_clients_tax_id (tax_id),
    CONSTRAINT fk_clients_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS providers (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id BIGINT UNSIGNED NOT NULL,
    primary_document VARCHAR(20) NULL,
    description TEXT NULL,
    default_service_radius_km DECIMAL(8,2) NOT NULL DEFAULT 10.00,
    average_rating DECIMAL(4,2) NOT NULL DEFAULT 0.00,
    total_reviews INT NOT NULL DEFAULT 0,
    pagbank_seller_id VARCHAR(100) NULL,
    pagbank_connect_status VARCHAR(40) NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_providers_user (user_id),
    KEY ix_providers_rating_active (average_rating, is_active),
    KEY ix_providers_pagbank_status (pagbank_connect_status),
    CONSTRAINT fk_providers_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS addresses (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id BIGINT UNSIGNED NULL,
    client_id BIGINT UNSIGNED NULL,
    provider_id BIGINT UNSIGNED NULL,
    address_type VARCHAR(40) NOT NULL,
    nickname VARCHAR(80) NULL,
    street VARCHAR(150) NOT NULL,
    number VARCHAR(20) NULL,
    complement VARCHAR(100) NULL,
    district VARCHAR(100) NULL,
    city VARCHAR(100) NOT NULL,
    state VARCHAR(2) NOT NULL,
    zip_code VARCHAR(10) NOT NULL,
    reference VARCHAR(150) NULL,
    latitude DECIMAL(10,7) NULL,
    longitude DECIMAL(10,7) NULL,
    location POINT SRID 4326 NOT NULL,
    is_primary TINYINT(1) NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    SPATIAL INDEX sx_addresses_location (location),
    KEY ix_addresses_user_type (user_id, address_type),
    KEY ix_addresses_client_type (client_id, address_type),
    KEY ix_addresses_provider_type (provider_id, address_type),
    CONSTRAINT fk_addresses_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE SET NULL ON UPDATE RESTRICT,
    CONSTRAINT fk_addresses_client
        FOREIGN KEY (client_id) REFERENCES clients(id)
        ON DELETE SET NULL ON UPDATE RESTRICT,
    CONSTRAINT fk_addresses_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE SET NULL ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS categories (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    slug VARCHAR(120) NOT NULL,
    description VARCHAR(255) NULL,
    icon VARCHAR(120) NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_categories_name (name),
    UNIQUE KEY uq_categories_slug (slug),
    KEY ix_categories_active_name (is_active, name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS provider_services (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    provider_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    title VARCHAR(120) NOT NULL,
    description TEXT NULL,
    unit_price DECIMAL(10,2) NOT NULL,
    price_unit VARCHAR(30) NOT NULL DEFAULT 'Service',
    service_radius_km DECIMAL(8,2) NOT NULL,
    estimated_duration_minutes INT NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    main_photo_url VARCHAR(255) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_provider_services_category_price (category_id, unit_price),
    KEY ix_provider_services_provider_active (provider_id, is_active),
    KEY ix_provider_services_category_active (category_id, is_active),
    CONSTRAINT fk_provider_services_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE CASCADE ON UPDATE RESTRICT,
    CONSTRAINT fk_provider_services_category
        FOREIGN KEY (category_id) REFERENCES categories(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS config (
    id INT AUTO_INCREMENT PRIMARY KEY,
    `key` VARCHAR(100) NOT NULL UNIQUE,
    `value` TEXT NOT NULL,
    `type` ENUM('string','int','decimal','bool','json') NOT NULL DEFAULT 'string',
    description VARCHAR(500) NULL,
    is_editable TINYINT(1) NOT NULL DEFAULT 1,
    updated_by_admin_id BIGINT UNSIGNED NULL,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX ix_config_key (`key`),
    CONSTRAINT fk_config_admin FOREIGN KEY (updated_by_admin_id) REFERENCES users(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS orders (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    client_id BIGINT UNSIGNED NOT NULL,
    provider_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    provider_service_id BIGINT UNSIGNED NOT NULL,
    service_address_id BIGINT UNSIGNED NOT NULL,
    title VARCHAR(150) NOT NULL,
    description TEXT NULL,
    base_amount DECIMAL(10,2) NOT NULL,
    final_amount DECIMAL(10,2) NULL,
    desired_at DATETIME NOT NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'DRAFT',
    notes TEXT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_orders_client_status (client_id, status),
    KEY ix_orders_provider_status (provider_id, status),
    KEY ix_orders_category_status (category_id, status),
    KEY ix_orders_desired_status (desired_at, status),
    CONSTRAINT fk_orders_client
        FOREIGN KEY (client_id) REFERENCES clients(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_orders_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_orders_category
        FOREIGN KEY (category_id) REFERENCES categories(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_orders_provider_service
        FOREIGN KEY (provider_service_id) REFERENCES provider_services(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_orders_service_address
        FOREIGN KEY (service_address_id) REFERENCES addresses(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS appointments (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    order_id BIGINT UNSIGNED NOT NULL,
    client_id BIGINT UNSIGNED NOT NULL,
    provider_id BIGINT UNSIGNED NOT NULL,
    address_id BIGINT UNSIGNED NOT NULL,
    start_at DATETIME NOT NULL,
    end_at DATETIME NULL,
    final_amount DECIMAL(10,2) NOT NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'SCHEDULED',
    started_at DATETIME NULL,
    awaiting_confirmation_at DATETIME NULL,
    client_confirmed_at DATETIME NULL,
    completed_at DATETIME NULL,
    disputed_at DATETIME NULL,
    cancelled_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_appointments_order (order_id),
    KEY ix_appointments_provider_start (provider_id, start_at),
    KEY ix_appointments_client_start (client_id, start_at),
    KEY ix_appointments_status_start (status, start_at),
    CONSTRAINT fk_appointments_order
        FOREIGN KEY (order_id) REFERENCES orders(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_appointments_client
        FOREIGN KEY (client_id) REFERENCES clients(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_appointments_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_appointments_address
        FOREIGN KEY (address_id) REFERENCES addresses(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS payments (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    order_id BIGINT UNSIGNED NOT NULL,
    appointment_id BIGINT UNSIGNED NULL,
    client_id BIGINT UNSIGNED NOT NULL,
    provider_id BIGINT UNSIGNED NOT NULL,
    applied_fee_percent DECIMAL(5,2) NULL,
    applied_fixed_fee_amount DECIMAL(10,2) NULL,
    gateway VARCHAR(30) NOT NULL DEFAULT 'PagBank',
    gateway_order_id VARCHAR(100) NULL,
    gateway_charge_id VARCHAR(100) NULL,
    gateway_release_id VARCHAR(100) NULL,
    checkout_url VARCHAR(255) NULL,
    idempotency_key VARCHAR(80) NOT NULL,
    gross_amount DECIMAL(10,2) NOT NULL,
    app_fee_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    provider_net_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    currency CHAR(3) NOT NULL DEFAULT 'BRL',
    payment_method VARCHAR(30) NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'PENDING',
    paid_at DATETIME NULL,
    held_at DATETIME NULL,
    released_at DATETIME NULL,
    failed_at DATETIME NULL,
    refunded_at DATETIME NULL,
    creation_payload_json JSON NULL,
    webhook_payload_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_payments_idempotency (idempotency_key),
    UNIQUE KEY uq_payments_gateway_order (gateway_order_id),
    KEY ix_payments_order_status (order_id, status),
    KEY ix_payments_appointment_status (appointment_id, status),
    KEY ix_payments_client_status (client_id, status),
    KEY ix_payments_provider_status (provider_id, status),
    CONSTRAINT fk_payments_order
        FOREIGN KEY (order_id) REFERENCES orders(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_payments_appointment
        FOREIGN KEY (appointment_id) REFERENCES appointments(id)
        ON DELETE SET NULL ON UPDATE RESTRICT,
    CONSTRAINT fk_payments_client
        FOREIGN KEY (client_id) REFERENCES clients(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_payments_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS payment_splits (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    payment_id BIGINT UNSIGNED NOT NULL,
    receiver_type VARCHAR(30) NOT NULL,
    user_id BIGINT UNSIGNED NULL,
    provider_id BIGINT UNSIGNED NULL,
    applied_amount DECIMAL(10,2) NOT NULL,
    applied_percent DECIMAL(8,4) NULL,
    gateway_split_id VARCHAR(100) NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'PENDING',
    released_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_payment_splits_payment_status (payment_id, status),
    KEY ix_payment_splits_receiver_type (receiver_type),
    CONSTRAINT fk_payment_splits_payment
        FOREIGN KEY (payment_id) REFERENCES payments(id)
        ON DELETE CASCADE ON UPDATE RESTRICT,
    CONSTRAINT fk_payment_splits_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE SET NULL ON UPDATE RESTRICT,
    CONSTRAINT fk_payment_splits_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE SET NULL ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS disputes (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    appointment_id BIGINT UNSIGNED NOT NULL,
    opened_by_user_id BIGINT UNSIGNED NOT NULL,
    reason VARCHAR(120) NOT NULL,
    description TEXT NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'OPEN',
    evidence_json JSON NULL,
    resolved_by_admin_id BIGINT UNSIGNED NULL,
    resolution_notes TEXT NULL,
    resolution_amount DECIMAL(10,2) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    resolved_at DATETIME NULL,
    PRIMARY KEY (id),
    KEY ix_disputes_status_created (status, created_at),
    KEY ix_disputes_appointment_status (appointment_id, status),
    CONSTRAINT fk_disputes_appointment
        FOREIGN KEY (appointment_id) REFERENCES appointments(id)
        ON DELETE CASCADE ON UPDATE RESTRICT,
    CONSTRAINT fk_disputes_opened_by_user
        FOREIGN KEY (opened_by_user_id) REFERENCES users(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_disputes_resolved_by_admin
        FOREIGN KEY (resolved_by_admin_id) REFERENCES users(id)
        ON DELETE SET NULL ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS reviews (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    appointment_id BIGINT UNSIGNED NOT NULL,
    order_id BIGINT UNSIGNED NOT NULL,
    client_id BIGINT UNSIGNED NOT NULL,
    provider_id BIGINT UNSIGNED NOT NULL,
    rating TINYINT UNSIGNED NOT NULL,
    comment VARCHAR(1000) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_reviews_appointment_client (appointment_id, client_id),
    KEY ix_reviews_provider_rating (provider_id, rating),
    CONSTRAINT fk_reviews_appointment
        FOREIGN KEY (appointment_id) REFERENCES appointments(id)
        ON DELETE CASCADE ON UPDATE RESTRICT,
    CONSTRAINT fk_reviews_order
        FOREIGN KEY (order_id) REFERENCES orders(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_reviews_client
        FOREIGN KEY (client_id) REFERENCES clients(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT fk_reviews_provider
        FOREIGN KEY (provider_id) REFERENCES providers(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS notifications (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id BIGINT UNSIGNED NOT NULL,
    type VARCHAR(50) NOT NULL,
    title VARCHAR(150) NOT NULL,
    message VARCHAR(500) NOT NULL,
    reference_type VARCHAR(50) NULL,
    reference_id BIGINT UNSIGNED NULL,
    payload_json JSON NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'PENDING',
    read_at DATETIME NULL,
    sent_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_notifications_user_status (user_id, status),
    KEY ix_notifications_reference (reference_type, reference_id),
    CONSTRAINT fk_notifications_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS admin_logs (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    admin_user_id BIGINT UNSIGNED NOT NULL,
    action VARCHAR(100) NOT NULL,
    entity_type VARCHAR(60) NOT NULL,
    entity_id BIGINT UNSIGNED NULL,
    payload_before_json JSON NULL,
    payload_after_json JSON NULL,
    origin_ip VARCHAR(45) NULL,
    user_agent VARCHAR(255) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_admin_logs_admin_date (admin_user_id, created_at),
    KEY ix_admin_logs_entity (entity_type, entity_id),
    CONSTRAINT fk_admin_logs_user
        FOREIGN KEY (admin_user_id) REFERENCES users(id)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
USE severino;

INSERT INTO categories (name, slug, description, icon, is_active)
VALUES
    ('Eletrica', 'eletrica', 'Servicos eletricos residenciais', 'bolt', 1),
    ('Hidraulica', 'hidraulica', 'Servicos hidraulicos residenciais', 'water', 1),
    ('Montagem de Moveis', 'montagem-de-moveis', 'Montagem e desmontagem de moveis', 'chair', 1),
    ('Diarista', 'diarista', 'Limpeza residencial recorrente', 'home', 1),
    ('Pintura', 'pintura', 'Pintura residencial e comercial', 'format_paint', 1),
    ('Marcenaria', 'marcenaria', 'Servicos de marcenaria sob medida', 'construction', 1),
    ('Jardinagem', 'jardinagem', 'Manutencao e cuidados com jardins', 'local_florist', 1),
    ('Limpeza Pesada', 'limpeza-pesada', 'Limpeza pos-obra e pesada', 'cleaning_services', 1),
    ('Tecnico em Eletrodomesticos', 'tecnico-em-eletrodomesticos', 'Instalacao e manutencao de eletrodomesticos', 'kitchen', 1),
    ('Pedreiro', 'pedreiro', 'Pequenas reformas e alvenaria', 'hardware', 1)
ON DUPLICATE KEY UPDATE
    description = VALUES(description),
    icon = VALUES(icon),
    is_active = VALUES(is_active);
USE severino;

INSERT INTO config (`key`, `value`, `type`, description, is_editable) VALUES
    ('AppOnline', '1', 'bool', 'Quando 0, a API responde 503 e o app forca logout (exceto Admin)', 1),
    ('PlatformFeePercent', '10.0', 'decimal', 'Percentual da taxa da plataforma sobre cada pagamento', 1),
    ('PlatformFeeType', 'percent', 'string', 'percent | fixed | hybrid', 1),
    ('PlatformFeeFixed', '0.00', 'decimal', 'Valor fixo somado ao split (se tipo hybrid ou fixed)', 1),
    ('AutoConfirmDays', '3', 'int', 'Dias para auto-confirmar conclusao caso cliente nao confirme', 1),
    ('MaxSearchRadiusKm', '100', 'int', 'Raio maximo permitido na busca por prestadores', 1)
ON DUPLICATE KEY UPDATE
    `value` = VALUES(`value`),
    `type` = VALUES(`type`),
    description = VALUES(description),
    is_editable = VALUES(is_editable);

USE severino;

CREATE TABLE IF NOT EXISTS refresh_tokens (
  id BIGINT AUTO_INCREMENT PRIMARY KEY,
  user_id BIGINT UNSIGNED NOT NULL,
  token_hash VARCHAR(128) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  expires_at DATETIME NOT NULL,
  revoked_at DATETIME NULL,
  replaced_by_id BIGINT NULL,
  origin_ip VARCHAR(45) NULL,
  user_agent VARCHAR(255) NULL,
  INDEX ix_refresh_user (user_id),
  INDEX ix_refresh_expires (expires_at),
  UNIQUE INDEX uq_refresh_token_hash (token_hash),
  CONSTRAINT fk_refresh_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_refresh_replaced_by FOREIGN KEY (replaced_by_id) REFERENCES refresh_tokens(id) ON DELETE SET NULL
) ENGINE=InnoDB CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

