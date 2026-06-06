USE demo
GO

SELECT
    o.number            AS [Номер заказа],
    o.order_date        AS [Дата],
    c.name              AS [Заказчик],
    p.name              AS [Продукция],
    oi.quantity          AS [Кол-во],
    oi.quantity * SUM(s.quantity * m.price) AS [Стоимость]
FROM Order_Items oi
JOIN Orders o        ON o.id = oi.order_id
JOIN Customers c     ON c.id = o.customer_id
JOIN Products p      ON p.id = oi.product_id
JOIN Specifications s ON s.product_id = p.id
JOIN Materials m     ON m.id = s.material_id
GROUP BY o.number, o.order_date, c.name, p.name, oi.quantity;
GO
