Реализация библиотеки для создания игр в жанре RPG
==================================================

Класс Атлас
-----------

Хранит изображения тайлов.
::
   
   public static void Set (int tile_w, int tile_h, string file_name)
Задать атлас.

Класс ImageAtlas
----------------

Хранит изображения тайлов.
::
   
   public static void Set (int tile_w, int tile_h, string file_name)
Задать атлас из файла file_name и размерами клетки tile_w, tile_h.

::

	public static void Get(int num, out int x, out int y)
	
Получить координаты x, y для ячейки атласа с номером num.

Класс RPGEngine
---------------

Главный класс библиотеки.
::
   
   public static void SetMap (Map m).
Задать карту.

Класс Graphics
--------------
Метод Inizialize - инициализирует окно с шириной width и высотой height.
::

	public static void Initialize(int width, int height)

Метод SetScreen - устанавливает матрицу экрана.
::

	public static void SetScreen(int[,] matrix)

Метод Update - обновляет изображение в окне. Рисует сетку ячеек.
::

	public static void Update()

Класс Map
---------


