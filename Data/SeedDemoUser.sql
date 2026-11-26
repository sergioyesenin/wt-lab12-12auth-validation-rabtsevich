-- Учебная запись WT-12. Логин student, пароль 1234.
INSERT INTO "Users" ("Login", "Password")
VALUES ('student', 'AQAAAAIAAYagAAAAEOICMaFNu9UFNb3JAUIQlrR5j/n5vsfeDJfjGW98wVBzjkdwsV7r+DCQdqfQyL0cCg==')
ON CONFLICT ("Login") DO NOTHING;
