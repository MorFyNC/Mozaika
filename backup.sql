--
-- PostgreSQL database dump
--

\restrict FL7B0RVdb1DsxWv1tMF1jl8iNbdSAgXjgfQtWjL1mJ6s0nImqlofaHkcuRaR661

-- Dumped from database version 17.6
-- Dumped by pg_dump version 17.6

-- Started on 2025-10-23 15:10:05

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 4857 (class 0 OID 16824)
-- Dependencies: 222
-- Data for Name: MaterialType; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."MaterialType" VALUES (1, 'Пластичные материалы', 0.120);
INSERT INTO public."MaterialType" VALUES (2, 'Добавка', 0.200);
INSERT INTO public."MaterialType" VALUES (3, 'Электролит', 0.150);
INSERT INTO public."MaterialType" VALUES (4, 'Глазурь', 0.300);
INSERT INTO public."MaterialType" VALUES (5, 'Пигмент', 0.250);


--
-- TOC entry 4859 (class 0 OID 16833)
-- Dependencies: 224
-- Data for Name: PcsType; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."PcsType" VALUES (1, 'кг');
INSERT INTO public."PcsType" VALUES (2, 'л');


--
-- TOC entry 4853 (class 0 OID 16808)
-- Dependencies: 218
-- Data for Name: Material; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Material" VALUES (1, 'Глина', 1, 15.29, 1570.00, 5500.00, 30, 1);
INSERT INTO public."Material" VALUES (2, 'Каолин', 1, 18.20, 1030.00, 3500.00, 25, 1);
INSERT INTO public."Material" VALUES (3, 'Гидрослюда', 1, 17.20, 2147.00, 3500.00, 25, 1);
INSERT INTO public."Material" VALUES (4, 'Монтмориллонит', 1, 17.67, 3000.00, 3000.00, 30, 1);
INSERT INTO public."Material" VALUES (5, 'Перлит', 2, 13.99, 150.00, 1000.00, 50, 2);
INSERT INTO public."Material" VALUES (6, 'Стекло', 2, 2.40, 3000.00, 1500.00, 500, 1);
INSERT INTO public."Material" VALUES (7, 'Дегидратированная глина', 2, 21.95, 3000.00, 2500.00, 20, 1);
INSERT INTO public."Material" VALUES (8, 'Шамот', 2, 27.50, 2300.00, 1960.00, 20, 1);
INSERT INTO public."Material" VALUES (9, 'Техническая сода', 3, 54.55, 1200.00, 1500.00, 25, 1);
INSERT INTO public."Material" VALUES (10, 'Жидкое стекло', 3, 76.59, 500.00, 1500.00, 15, 1);
INSERT INTO public."Material" VALUES (11, 'Кварц', 4, 375.96, 1500.00, 2500.00, 10, 1);
INSERT INTO public."Material" VALUES (12, 'Полевой шпат', 4, 15.99, 750.00, 1500.00, 100, 1);
INSERT INTO public."Material" VALUES (13, 'Краска-раствор', 5, 200.90, 1496.00, 2500.00, 5, 2);
INSERT INTO public."Material" VALUES (14, 'Порошок цветной', 5, 84.39, 511.00, 1750.00, 25, 1);
INSERT INTO public."Material" VALUES (15, 'Кварцевый песок', 2, 4.29, 3000.00, 1600.00, 50, 1);
INSERT INTO public."Material" VALUES (16, 'Жильный кварц', 2, 18.60, 2556.00, 1600.00, 25, 1);
INSERT INTO public."Material" VALUES (17, 'Барий углекислый', 4, 303.64, 340.00, 1500.00, 25, 1);
INSERT INTO public."Material" VALUES (18, 'Бура техническая', 4, 125.99, 165.00, 1300.00, 25, 1);
INSERT INTO public."Material" VALUES (19, 'Углещелочной реагент', 3, 3.45, 450.00, 1100.00, 25, 1);
INSERT INTO public."Material" VALUES (20, 'Пирофосфат натрия', 3, 700.99, 356.00, 1200.00, 25, 1);


--
-- TOC entry 4865 (class 0 OID 16860)
-- Dependencies: 230
-- Data for Name: SupplierType; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."SupplierType" VALUES (1, 'ЗАО');
INSERT INTO public."SupplierType" VALUES (2, 'ООО');
INSERT INTO public."SupplierType" VALUES (3, 'ПАО');
INSERT INTO public."SupplierType" VALUES (4, 'ОАО');


--
-- TOC entry 4863 (class 0 OID 16851)
-- Dependencies: 228
-- Data for Name: Supplier; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Supplier" VALUES (5, 'БрянскСтройресурс', 1, '9432455179', 8, '2015-12-20');
INSERT INTO public."Supplier" VALUES (6, 'Стройкомплект', 1, '7803888520', 7, '2017-09-13');
INSERT INTO public."Supplier" VALUES (7, 'Железногорская руда', 2, '8430391035', 7, '2016-12-23');
INSERT INTO public."Supplier" VALUES (8, 'Белая гора', 2, '4318170454', 8, '2019-05-27');
INSERT INTO public."Supplier" VALUES (9, 'Тульский обрабатывающий завод ', 2, '7687851800', 7, '2015-06-16');
INSERT INTO public."Supplier" VALUES (10, 'ГорТехРазработка', 3, '6119144874', 9, '2021-12-27');
INSERT INTO public."Supplier" VALUES (11, 'Сапфир', 4, '1122170258', 3, '2022-04-10');
INSERT INTO public."Supplier" VALUES (12, 'ХимБытСервис', 3, '8355114917', 5, '2022-03-13');
INSERT INTO public."Supplier" VALUES (13, 'ВоронежРудоКомбинат', 4, '3532367439', 8, '2023-11-11');
INSERT INTO public."Supplier" VALUES (14, 'Смоленский добывающий комбинат', 4, '2362431140', 3, '2018-11-23');
INSERT INTO public."Supplier" VALUES (15, 'МосКарьер', 3, '4159215346', 2, '2012-07-07');
INSERT INTO public."Supplier" VALUES (16, 'КурскРесурс', 1, '9032455179', 4, '2021-07-23');
INSERT INTO public."Supplier" VALUES (17, 'Нижегородская разработка', 4, '3776671267', 9, '2016-05-23');
INSERT INTO public."Supplier" VALUES (18, 'Речная долина', 4, '7447864518', 8, '2015-06-25');
INSERT INTO public."Supplier" VALUES (19, 'Карелия добыча', 3, '9037040523', 6, '2017-03-09');
INSERT INTO public."Supplier" VALUES (20, 'Московский ХимЗавод', 3, '6221520857', 4, '2015-05-07');
INSERT INTO public."Supplier" VALUES (21, 'Горная компания', 1, '2262431140', 3, '2020-12-22');
INSERT INTO public."Supplier" VALUES (22, 'Минерал Ресурс', 2, '4155215346', 7, '2015-05-22');
INSERT INTO public."Supplier" VALUES (23, 'Арсенал', 1, '3961234561', 5, '2010-11-25');
INSERT INTO public."Supplier" VALUES (24, 'КамчаткаСтройМинералы', 1, '9600275878', 7, '2016-12-20');


--
-- TOC entry 4855 (class 0 OID 16817)
-- Dependencies: 220
-- Data for Name: MaterialSupplier; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."MaterialSupplier" VALUES (1, 13, 23);
INSERT INTO public."MaterialSupplier" VALUES (2, 2, 7);
INSERT INTO public."MaterialSupplier" VALUES (3, 2, 13);
INSERT INTO public."MaterialSupplier" VALUES (4, 6, 23);
INSERT INTO public."MaterialSupplier" VALUES (5, 15, 5);
INSERT INTO public."MaterialSupplier" VALUES (6, 5, 10);
INSERT INTO public."MaterialSupplier" VALUES (7, 1, 8);
INSERT INTO public."MaterialSupplier" VALUES (8, 15, 24);
INSERT INTO public."MaterialSupplier" VALUES (9, 7, 13);
INSERT INTO public."MaterialSupplier" VALUES (10, 12, 8);
INSERT INTO public."MaterialSupplier" VALUES (11, 1, 5);
INSERT INTO public."MaterialSupplier" VALUES (12, 14, 23);
INSERT INTO public."MaterialSupplier" VALUES (13, 16, 21);
INSERT INTO public."MaterialSupplier" VALUES (14, 12, 5);
INSERT INTO public."MaterialSupplier" VALUES (15, 3, 13);
INSERT INTO public."MaterialSupplier" VALUES (16, 6, 24);
INSERT INTO public."MaterialSupplier" VALUES (17, 12, 16);
INSERT INTO public."MaterialSupplier" VALUES (18, 4, 13);
INSERT INTO public."MaterialSupplier" VALUES (19, 11, 15);
INSERT INTO public."MaterialSupplier" VALUES (20, 17, 21);
INSERT INTO public."MaterialSupplier" VALUES (21, 10, 16);
INSERT INTO public."MaterialSupplier" VALUES (22, 8, 21);
INSERT INTO public."MaterialSupplier" VALUES (23, 1, 10);
INSERT INTO public."MaterialSupplier" VALUES (24, 11, 19);
INSERT INTO public."MaterialSupplier" VALUES (25, 3, 7);
INSERT INTO public."MaterialSupplier" VALUES (26, 5, 13);
INSERT INTO public."MaterialSupplier" VALUES (27, 8, 23);
INSERT INTO public."MaterialSupplier" VALUES (28, 17, 24);
INSERT INTO public."MaterialSupplier" VALUES (29, 18, 24);
INSERT INTO public."MaterialSupplier" VALUES (30, 9, 22);
INSERT INTO public."MaterialSupplier" VALUES (31, 20, 24);
INSERT INTO public."MaterialSupplier" VALUES (32, 3, 8);
INSERT INTO public."MaterialSupplier" VALUES (33, 16, 19);
INSERT INTO public."MaterialSupplier" VALUES (34, 5, 14);
INSERT INTO public."MaterialSupplier" VALUES (35, 15, 19);
INSERT INTO public."MaterialSupplier" VALUES (36, 4, 8);
INSERT INTO public."MaterialSupplier" VALUES (37, 13, 16);
INSERT INTO public."MaterialSupplier" VALUES (38, 6, 11);
INSERT INTO public."MaterialSupplier" VALUES (39, 14, 16);
INSERT INTO public."MaterialSupplier" VALUES (40, 2, 5);
INSERT INTO public."MaterialSupplier" VALUES (41, 10, 22);
INSERT INTO public."MaterialSupplier" VALUES (42, 18, 11);
INSERT INTO public."MaterialSupplier" VALUES (43, 7, 15);
INSERT INTO public."MaterialSupplier" VALUES (44, 18, 17);
INSERT INTO public."MaterialSupplier" VALUES (45, 4, 7);
INSERT INTO public."MaterialSupplier" VALUES (46, 10, 20);
INSERT INTO public."MaterialSupplier" VALUES (47, 10, 11);
INSERT INTO public."MaterialSupplier" VALUES (48, 14, 20);
INSERT INTO public."MaterialSupplier" VALUES (49, 14, 12);
INSERT INTO public."MaterialSupplier" VALUES (50, 19, 20);
INSERT INTO public."MaterialSupplier" VALUES (51, 11, 18);
INSERT INTO public."MaterialSupplier" VALUES (52, 16, 17);
INSERT INTO public."MaterialSupplier" VALUES (53, 13, 20);
INSERT INTO public."MaterialSupplier" VALUES (54, 11, 17);
INSERT INTO public."MaterialSupplier" VALUES (55, 7, 6);
INSERT INTO public."MaterialSupplier" VALUES (56, 15, 18);
INSERT INTO public."MaterialSupplier" VALUES (57, 17, 11);
INSERT INTO public."MaterialSupplier" VALUES (58, 8, 6);
INSERT INTO public."MaterialSupplier" VALUES (59, 7, 11);
INSERT INTO public."MaterialSupplier" VALUES (60, 3, 9);
INSERT INTO public."MaterialSupplier" VALUES (61, 20, 11);
INSERT INTO public."MaterialSupplier" VALUES (62, 5, 9);
INSERT INTO public."MaterialSupplier" VALUES (63, 9, 11);
INSERT INTO public."MaterialSupplier" VALUES (64, 1, 14);
INSERT INTO public."MaterialSupplier" VALUES (65, 9, 20);
INSERT INTO public."MaterialSupplier" VALUES (66, 4, 14);
INSERT INTO public."MaterialSupplier" VALUES (67, 19, 16);
INSERT INTO public."MaterialSupplier" VALUES (68, 9, 12);
INSERT INTO public."MaterialSupplier" VALUES (69, 18, 6);
INSERT INTO public."MaterialSupplier" VALUES (70, 20, 9);
INSERT INTO public."MaterialSupplier" VALUES (71, 16, 14);
INSERT INTO public."MaterialSupplier" VALUES (72, 6, 6);
INSERT INTO public."MaterialSupplier" VALUES (73, 19, 12);
INSERT INTO public."MaterialSupplier" VALUES (74, 17, 9);
INSERT INTO public."MaterialSupplier" VALUES (75, 20, 12);
INSERT INTO public."MaterialSupplier" VALUES (76, 2, 9);
INSERT INTO public."MaterialSupplier" VALUES (77, 8, 15);
INSERT INTO public."MaterialSupplier" VALUES (78, 19, 9);
INSERT INTO public."MaterialSupplier" VALUES (79, 13, 12);
INSERT INTO public."MaterialSupplier" VALUES (80, 12, 14);


--
-- TOC entry 4861 (class 0 OID 16842)
-- Dependencies: 226
-- Data for Name: ProductType; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."ProductType" VALUES (1, 'Тип продукции 1', 1.2000);
INSERT INTO public."ProductType" VALUES (2, 'Тип продукции 2', 8.5900);
INSERT INTO public."ProductType" VALUES (3, 'Тип продукции 3', 3.4500);
INSERT INTO public."ProductType" VALUES (4, 'Тип продукции 4', 5.6000);


--
-- TOC entry 4867 (class 0 OID 16910)
-- Dependencies: 232
-- Data for Name: Product; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Product" VALUES (3, 'Новый', 1, 11);
INSERT INTO public."Product" VALUES (1, 'Первый продукт', 2, 10);
INSERT INTO public."Product" VALUES (2, 'asd', 3, 123);


--
-- TOC entry 4869 (class 0 OID 16924)
-- Dependencies: 234
-- Data for Name: Material_Product; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Material_Product" VALUES (2, 3, 6, 10);
INSERT INTO public."Material_Product" VALUES (1, 2, 4, 123);


--
-- TOC entry 4875 (class 0 OID 0)
-- Dependencies: 233
-- Name: Material_Product_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Material_Product_Id_seq"', 2, true);


--
-- TOC entry 4876 (class 0 OID 0)
-- Dependencies: 231
-- Name: Product_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Product_Id_seq"', 3, true);


--
-- TOC entry 4877 (class 0 OID 0)
-- Dependencies: 217
-- Name: material_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.material_id_seq', 20, true);


--
-- TOC entry 4878 (class 0 OID 0)
-- Dependencies: 219
-- Name: material_supplier_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.material_supplier_id_seq', 80, true);


--
-- TOC entry 4879 (class 0 OID 0)
-- Dependencies: 221
-- Name: material_type_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.material_type_id_seq', 5, true);


--
-- TOC entry 4880 (class 0 OID 0)
-- Dependencies: 223
-- Name: pcs_type_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.pcs_type_id_seq', 2, true);


--
-- TOC entry 4881 (class 0 OID 0)
-- Dependencies: 225
-- Name: product_type_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_type_id_seq', 4, true);


--
-- TOC entry 4882 (class 0 OID 0)
-- Dependencies: 227
-- Name: supplier_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.supplier_id_seq', 24, true);


--
-- TOC entry 4883 (class 0 OID 0)
-- Dependencies: 229
-- Name: supplier_type_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.supplier_type_id_seq', 4, true);


-- Completed on 2025-10-23 15:10:05

--
-- PostgreSQL database dump complete
--

\unrestrict FL7B0RVdb1DsxWv1tMF1jl8iNbdSAgXjgfQtWjL1mJ6s0nImqlofaHkcuRaR661

