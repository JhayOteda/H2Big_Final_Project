CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `customers` (
    `id` int NOT NULL AUTO_INCREMENT,
    `full_name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `contact_no` varchar(15) CHARACTER SET utf8mb4 NULL,
    `address` longtext CHARACTER SET utf8mb4 NULL,
    `bottle_debt` int NOT NULL,
    CONSTRAINT `PK_customers` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `products` (
    `id` int NOT NULL AUTO_INCREMENT,
    `name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `price` decimal(10,2) NOT NULL,
    `stock_qty` int NOT NULL,
    `is_active` tinyint(1) NOT NULL,
    CONSTRAINT `PK_products` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `users` (
    `id` int NOT NULL AUTO_INCREMENT,
    `username` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `password_hash` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `role` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `is_active` tinyint(1) NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_users` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `transactions` (
    `id` int NOT NULL AUTO_INCREMENT,
    `customer_id` int NOT NULL,
    `rider_id` int NULL,
    `total_amount` decimal(10,2) NOT NULL,
    `status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `type` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_transactions` PRIMARY KEY (`id`),
    CONSTRAINT `FK_transactions_customers_customer_id` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_transactions_users_rider_id` FOREIGN KEY (`rider_id`) REFERENCES `users` (`id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;

CREATE TABLE `bottle_ledger` (
    `id` int NOT NULL AUTO_INCREMENT,
    `customer_id` int NOT NULL,
    `transaction_id` int NOT NULL,
    `bottles_out` int NOT NULL,
    `bottles_in` int NOT NULL,
    `recorded_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_bottle_ledger` PRIMARY KEY (`id`),
    CONSTRAINT `FK_bottle_ledger_customers_customer_id` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_bottle_ledger_transactions_transaction_id` FOREIGN KEY (`transaction_id`) REFERENCES `transactions` (`id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

INSERT INTO `users` (`id`, `created_at`, `is_active`, `password_hash`, `role`, `username`)
VALUES (1, TIMESTAMP '2025-01-01 00:00:00', TRUE, '$2a$11$K2FPkMN0kSGIAcjMFpKiOeDQkGj/SYpFxJZJN/U1Q6FtFBG5GXWWW', 'admin', 'admin');

CREATE INDEX `IX_bottle_ledger_customer_id` ON `bottle_ledger` (`customer_id`);

CREATE INDEX `IX_bottle_ledger_transaction_id` ON `bottle_ledger` (`transaction_id`);

CREATE INDEX `IX_transactions_customer_id` ON `transactions` (`customer_id`);

CREATE INDEX `IX_transactions_rider_id` ON `transactions` (`rider_id`);

CREATE UNIQUE INDEX `IX_users_username` ON `users` (`username`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260509143813_InitialCreate', '8.0.2');

COMMIT;

