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