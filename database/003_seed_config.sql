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
