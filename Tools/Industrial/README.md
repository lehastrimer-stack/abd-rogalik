# Промзона

Источники пиксельных рисунков находятся в этой папке. Готовые текстуры и `Plan.json` лежат в [Assets/Resources/Industrial](../../Assets/Resources/Industrial). Запускайте команды из корня проекта. Понадобится Node.js.

```powershell
node Tools/Industrial/foes.cjs --write
node Tools/Industrial/oil.cjs --write
node Tools/Industrial/rooms.cjs --write
node Tools/Industrial/check.cjs
```

Без `--write` скрипты сохраняют результат в `Build/IndustrialArt/Draft`. Для проверки такого варианта добавьте `--draft` к команде проверки. Увеличенные примеры кадров и комнат попадают в `Build/IndustrialArt`. При перерисовке существующих ресурсов Unity сохраняет их GUID.

## Кадры

- [foes.cjs](foes.cjs) задаёт контуры на пиксельной сетке, цвета, позы и смещения частей тела. Строки листа идут в порядке от дрона-самолёта до болтов. В каждой строке восемь кадров движения, четыре кадра подготовки атаки и обломки. Последняя строка содержит снаряды. Размер ячейки 64 × 64.
- [oil.cjs](oil.cjs) рисует Мазута в ячейках 128 × 112. Строки отвечают за ожидание, сборку из лужи, удар и движение в жидкой форме. Погружение использует обратный порядок сборки. У эффектов ячейки 64 × 96. На первой строке столбы, на второй разлив, снаряд и предупреждения, на третьей пузырьки.
- [plant.cjs](plant.cjs) рисует пол и оборудование, [rooms.cjs](rooms.cjs) расставляет их. Начало координат каждой комнаты находится слева вверху игровой части пола. Вызов `p.block(x,y,w,h,rise)` задаёт основание препятствия и высоту его видимой верхней части. Стены и силуэт завода выходят за границы пола.
- [check.cjs](check.cjs) сверяет размеры листов, проверяет пересечения препятствий и ищет путь из центра до всех доступных точек пола и подходов к дверям.

## Проверки сборки

```powershell
Build\Windows\abdrogalik.exe -batchmode -nographics --test-industrial -logFile industrial-test.log
Build\Windows\abdrogalik.exe -batchmode -force-d3d11 --preview-industrial -logFile industrial-preview.log
Build\Windows\abdrogalik.exe -batchmode -force-d3d11 --preview-industrial-reel -logFile industrial-reel.log
node Tools/Apartment/tour.cjs --industrial
```

Дождитесь завершения каждого процесса игры перед следующей командой. Проверка `--test-industrial` охватывает переход с предыдущих этажей, тысячу маршрутов, рабочие двери, врагов, отравление, броню и бой с «Квасобоем» до выхода через грузовой лифт. Она также входит в общую проверку `--test`.

Режим `--preview-industrial` сохраняет отдельные кадры в `Build/Previews/Industrial`. Для ролика игра записывает кадры и события звука в `Build/Previews/IndustrialReel`. После показа цехов начинается отдельный бой с четырьмя сердцами. Общий для двух этажей скрипт `tour.cjs` собирает игровые звуки и кадры с помощью FFmpeg в `Build/Previews/Industrial/Industrial.mp4` с частотой 30 кадров в секунду.
