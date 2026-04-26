-- ==========================================================
-- LuxuryCo - Agregar productos de ejemplo para Hombres (Versión Robusta)
-- ==========================================================

-- 1. Asegurar que las Categorías existen
INSERT INTO categoria (id_categoria, nombre, descripcion)
VALUES 
(4, 'Hoodies', 'Sudaderas con capucha, algodón premium'),
(2, 'Camisetas Oversize', 'Camisetas con corte oversized y fit holgado'),
(7, 'Cargo Pants', 'Pantalones cargo con bolsillos laterales')
ON CONFLICT (id_categoria) DO NOTHING;

-- 2. Asegurar que las Marcas existen
INSERT INTO marca (id_marca, nombre, descripcion, logo_url)
VALUES 
(1, 'MONEY MAKERS', 'Marca urbana premium enfocada en streetwear de lujo', ''),
(2, 'Y/OUT', 'Marca minimalista con prendas de alta calidad', ''),
(3, 'BLOW UP', 'Streetwear explosivo con diseños gráficos únicos', '')
ON CONFLICT (id_marca) DO NOTHING;

-- 3. Insertar Productos (Haciendo coincidir la sección 'Hombre')
INSERT INTO producto (nombre, descripcion, precio, stock, activo, id_categoria, id_marca, seccion) 
VALUES 
('Hoodie Premium Black', 'Hoodie de algodón de alta calidad con diseño minimalista. Perfecto para el invierno urbano.', 180000.00, 50, true, 4, 1, 'Hombre'),
('Oversize Graphic Tee', 'Camiseta con corte oversized y estampado artístico en la espalda. Estilo urbano puro.', 85000.00, 100, true, 2, 2, 'Hombre'),
('Urban Cargo Pants Khaki', 'Pantalones cargo con múltiples bolsillos y ajuste ergonómico. Durabilidad y estilo.', 220000.00, 30, true, 7, 3, 'Hombre')
ON CONFLICT DO NOTHING;

-- 4. Vincular Imágenes
INSERT INTO imagen_producto (id_producto, url_imagen, principal, orden)
SELECT id_producto, '/uploads/hoodie_men.png', true, 1 FROM producto WHERE nombre = 'Hoodie Premium Black' AND NOT EXISTS (SELECT 1 FROM imagen_producto WHERE url_imagen = '/uploads/hoodie_men.png');

INSERT INTO imagen_producto (id_producto, url_imagen, principal, orden)
SELECT id_producto, '/uploads/tshirt_men.png', true, 1 FROM producto WHERE nombre = 'Oversize Graphic Tee' AND NOT EXISTS (SELECT 1 FROM imagen_producto WHERE url_imagen = '/uploads/tshirt_men.png');

INSERT INTO imagen_producto (id_producto, url_imagen, principal, orden)
SELECT id_producto, '/uploads/cargo_men.png', true, 1 FROM producto WHERE nombre = 'Urban Cargo Pants Khaki' AND NOT EXISTS (SELECT 1 FROM imagen_producto WHERE url_imagen = '/uploads/cargo_men.png');

-- Verificar:
SELECT p.id_producto, p.nombre, p.seccion, c.nombre as categoria, m.nombre as marca, i.url_imagen 
FROM producto p 
JOIN categoria c ON p.id_categoria = c.id_categoria
JOIN marca m ON p.id_marca = m.id_marca
LEFT JOIN imagen_producto i ON p.id_producto = i.id_producto
WHERE p.seccion = 'Hombre';
