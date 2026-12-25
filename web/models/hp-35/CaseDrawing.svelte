<!--
  @component Everything that does not move: the case with its labels, the frame, and the name plate (hp35-look.md).
-->
<svelte:options runes />

<script lang="ts">
  import { createGrain } from './grain';
  import { keyPlaces } from './key-places';
  import Label from './Label.svelte';
  import { createLabel, createSpacedText, panelOutline } from './labels';

  /** The outline of the whole device. */
  const caseOutline =
    'M 230,62 H 1260 Q 1280,62 1292,78 Q 1326,112 1330,150 C 1346,290 1358,440 1370,600 C 1388,900 1395,1200 1395,1500 ' +
    'V 2380 Q 1395,2400 1375,2400 H 115 Q 95,2400 95,2380 ' +
    'V 1500 C 95,1200 102,900 120,600 C 132,440 144,290 160,150 Q 164,112 198,78 Q 210,62 230,62 Z';
  const rim =
    'M 232,66 H 1258 Q 1281,66 1284,88 C 1300,260 1322,420 1336,600 C 1356,900 1366,1200 1368,1500 L 1376,2220 V 2396 ' +
    'H 114 V 2220 L 122,1500 C 124,1200 134,900 154,600 C 168,420 190,260 206,88 Q 209,66 232,66 Z';

  /** Between the rim and the display window and frame */
  const groove =
    'M 246,96 H 1244 Q 1264,96 1266,116 L 1272,430 L 1328,2384 H 162 L 218,430 L 224,116 Q 226,96 246,96 Z';
  const feet =
    'M 98,2226 Q 98,2206 118,2204 L 150,2200 Q 160,2200 161,2212 L 170,2398 H 118 Q 106,2398 104,2386 Z ' +
    'M 1392,2226 Q 1392,2206 1372,2204 L 1340,2200 Q 1330,2200 1329,2212 L 1320,2398 H 1372 Q 1384,2398 1386,2386 Z';
  const feetLights = 'M 150,2212 L 158,2384 M 1340,2212 L 1332,2384';

  const frame =
    'M 252,430 H 1238 Q 1257.5,430 1258,450 L 1314.5,2350 Q 1315,2370 1295,2370 H 195 Q 175,2370 175.5,2350 L 232,450 Q 232.5,430 252,430 Z';
  const panelBevel =
    'M 260,438 H 1230 Q 1249,438 1250,456 L 1304,2288 H 186 L 240,456 Q 241,438 260,438 Z';
  const panel =
    'M 272,458 H 1218 Q 1232,458 1233,474 L 1284,2276 H 206 L 257,474 Q 258,458 272,458 Z';
  const panelArea = { x: 206, y: 458, width: 1078, height: 1818 };
  const lightGrain = createGrain(35, panelArea);
  const darkGrain = createGrain(1972, panelArea);

  const labelDistance = 16;
  const switchBaseline = 523;
  const plateBaseline = 2338;
  const smallCapHeight = 24;
  const panelLabels = [
    ...createSpacedText('OFF', 313, 25, switchBaseline, smallCapHeight, panelOutline),
    ...createSpacedText('ON', 566, 26, switchBaseline, smallCapHeight, panelOutline),
    ...keyPlaces
      .filter((place) => !place.hasLabelOnKey)
      .flatMap(({ label, x, opening }) => createLabel(label, x, opening.y - labelDistance, 35, panelOutline)),
  ];
  const plateLabels = [
    ...createSpacedText('CALCSEUM', 420, 78, plateBaseline, smallCapHeight),
    ...createSpacedText('35', 1150, 26, plateBaseline, smallCapHeight),
  ];
</script>

<defs>
  <linearGradient id="hp35-case-color">
    <stop offset="0" stop-color="#5A5852" />
    <stop offset="0.045" stop-color="#32312D" />
    <stop offset="0.955" stop-color="#32312D" />
    <stop offset="1" stop-color="#5A5852" />
  </linearGradient>
  <linearGradient id="hp35-silver-color" x2="0" y2="1">
    <stop offset="0" stop-color="#A79F8C" />
    <stop offset="0.35" stop-color="#E2DAC5" />
    <stop offset="0.7" stop-color="#C9C1AD" />
    <stop offset="1" stop-color="#8B8373" />
  </linearGradient>
  <!-- Diagonal in real units: those of the box around the frame would skew it. -->
  <linearGradient id="hp35-frame-color" gradientUnits="userSpaceOnUse" x1="175" y1="430" x2="1315" y2="2370">
    <stop offset="0" stop-color="#E2DAC5" />
    <stop offset="0.35" stop-color="#A79F8C" />
    <stop offset="0.7" stop-color="#D5CDB8" />
    <stop offset="1" stop-color="#A79F8C" />
  </linearGradient>
  <linearGradient id="hp35-bevel-color">
    <stop offset="0" stop-color="#5C564D" />
    <stop offset="0.03" stop-color="#4A453D" />
    <stop offset="0.96" stop-color="#4A453D" />
    <stop offset="1" stop-color="#1F1C19" />
  </linearGradient>
  <clipPath id="hp35-panel"><path d={panel} /></clipPath>
</defs>

<g stroke-linecap="round">
  <path id="hp35-outline" d={caseOutline} fill="url(#hp35-case-color)" />
  <path d={rim} fill="#1E1B18" stroke="#0C0B0A" stroke-width="8" />
  <path d={rim} fill="none" stroke="#6E6A62" stroke-width="3" />
  <path d={groove} fill="#100E0D" stroke="#4A463F" stroke-width="2.5" />
  <path d={feet} fill="#0D0C0C" />
  <path d={feetLights} stroke="#55524C" stroke-width="4" />

  <path d="M 240,112 H 1250 L 1260,385 H 230 Z" fill="#2B1919" stroke="#4C3434" stroke-width="2" />
  <rect x="275" y="155" width="940" height="170" rx="12" fill="#100202" stroke="#5A1119" stroke-width="3" />
  <path d="M 230,392 H 1260 L 1261,420 H 229 Z" fill="url(#hp35-silver-color)" />

  <path d={panelBevel} fill="url(#hp35-bevel-color)" />
  <path d={panel} fill="#3B3731" stroke="#332F2A" stroke-width="4" />
  <g clip-path="url(#hp35-panel)">
    <path d={lightGrain} fill="#8A8274" fill-opacity="0.22" />
    <path d={darkGrain} fill-opacity="0.25" />
  </g>

  <rect x="230" y="2295" width="1030" height="70" fill="#141316" />
  <Label paths={plateLabels} color="#D8D4C8" />
  <path d={frame} fill="none" stroke="url(#hp35-frame-color)" stroke-width="12" />
  <Label paths={panelLabels} color="#E6DFC4" />
</g>
