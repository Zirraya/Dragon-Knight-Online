-- Database.cs подключается к схеме `dragonknightonline`, но раньше её никто не создавал.
CREATE DATABASE IF NOT EXISTS dragonknightonline
    CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE dragonknightonline;

CREATE TABLE accounts
(
    id INT AUTO_INCREMENT PRIMARY KEY,

    username VARCHAR(64) NOT NULL UNIQUE,
    password VARCHAR(128) NOT NULL,

    created TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE characters
(
    id INT AUTO_INCREMENT PRIMARY KEY,

    account_id INT NOT NULL,

    name VARCHAR(32) NOT NULL,

    class_id INT DEFAULT 1,
    gender INT DEFAULT 0,

    hair INT DEFAULT 0,
    face INT DEFAULT 0,
    hair_color INT DEFAULT 0,
    wire_appearance VARBINARY(76) NULL,
    quickbar VARBINARY(4096) NULL,
    silver INT NOT NULL DEFAULT 0,
    starter_egg_granted BOOLEAN NOT NULL DEFAULT FALSE,
    starter_essence_granted BOOLEAN NOT NULL DEFAULT FALSE,
    movement_speed INT NOT NULL DEFAULT 700,


    level INT DEFAULT 1,
    exp INT DEFAULT 0,


    hp INT DEFAULT 100,
    mp INT DEFAULT 100,


    x FLOAT DEFAULT 100,
    y FLOAT DEFAULT 200,
    z FLOAT DEFAULT 0,


    map INT DEFAULT 1,


    FOREIGN KEY(account_id)
    REFERENCES accounts(id)
    ON DELETE CASCADE
);

CREATE TABLE character_items
(
    character_id INT NOT NULL,
    slot SMALLINT UNSIGNED NOT NULL,
    item_id SMALLINT UNSIGNED NOT NULL,
    dragon_slot TINYINT UNSIGNED NULL,
    dragon_growth TINYINT UNSIGNED NOT NULL DEFAULT 0,
    dragon_satiety TINYINT UNSIGNED NOT NULL DEFAULT 100,
    dragon_satiety_updated TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    backpack_slot SMALLINT UNSIGNED NULL,
    equipment_slot TINYINT UNSIGNED NULL,
    quantity SMALLINT UNSIGNED NOT NULL DEFAULT 1,
    PRIMARY KEY (character_id, slot),
    FOREIGN KEY (character_id) REFERENCES characters (id) ON DELETE CASCADE
);

CREATE TABLE character_quests
(
    character_id INT NOT NULL,
    quest_id INT NOT NULL,
    kills SMALLINT UNSIGNED NOT NULL DEFAULT 0,
    completed BOOLEAN NOT NULL DEFAULT FALSE,
    PRIMARY KEY (character_id, quest_id),
    FOREIGN KEY (character_id) REFERENCES characters (id) ON DELETE CASCADE
);
