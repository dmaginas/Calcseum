<!-- @component Everything that does not move: the case, the faceplate, and the name strip (datamath-look.md). -->
<script lang="ts">
  import { caseOutline, drawingSize } from './drawing';
  import { nameLabel, twoLabel } from './line-labels';

  const rim =
    'M 163,266 H 667 C 706,266 733,298 735,345 C 740,430 753,520 753,620 C 753,860 750,1100 747,1367 ' +
    'H 83 C 80,1100 77,860 77,620 C 77,520 90,430 95,345 C 97,298 124,266 163,266 Z';
  const frontEdge = 'M 83,1367 H 747 L 780,1425 H 50 Z';
  const faceplate =
    'M 167,293 H 663 C 688,293 707,313 709,338 L 710,360 C 715,440 728,520 728,620 C 728,860 725,1100 722,1342 ' +
    'H 108 C 105,1100 102,860 102,620 C 102,520 115,440 120,360 L 121,338 C 123,313 142,293 167,293 Z';

  const windowTop = 293;
  const recessTop = 375;
  const stripTop = 451;
  const stripBottom = 555;
  const nameBaseline = 530;
</script>

<defs>
  <linearGradient id="datamath-case-color">
    <stop offset="0" stop-color="#9A8562" />
    <stop offset="0.14" stop-color="#B8A078" />
    <stop offset="0.86" stop-color="#B8A078" />
    <stop offset="1" stop-color="#9A8562" />
  </linearGradient>
  <linearGradient id="datamath-rim-color" x2="0" y2="1">
    <stop offset="0" stop-color="#DCC6A0" />
    <stop offset="0.25" stop-color="#C5AC80" />
  </linearGradient>
  <clipPath id="datamath-case"><path d={caseOutline} /></clipPath>
  <clipPath id="datamath-faceplate"><path d={faceplate} /></clipPath>
</defs>

{#snippet band(color: string, top: number, bottom: number)}
  <rect y={top} width={drawingSize.width} height={bottom - top} fill={color} />
{/snippet}

<path id="datamath-outline" d={caseOutline} fill="url(#datamath-case-color)" />
<path d={frontEdge} fill="#A38D68" clip-path="url(#datamath-case)" />
<path d={rim} fill="url(#datamath-rim-color)" />
<path d={faceplate} fill="#252523" />
<g clip-path="url(#datamath-faceplate)">
  {@render band('#3A0A10', windowTop, recessTop)}
  {@render band('#0A0808', recessTop, stripTop)}
  {@render band('#1D1D1C', stripTop, stripBottom)}
  <path d="M 0,{stripTop} H {drawingSize.width} M 0,{stripBottom} H {drawingSize.width}" stroke="#45443F" stroke-width="2" />
</g>
<g class="label">
  <path d={nameLabel.lines} transform="translate(229 {nameBaseline})" />
  <path d={twoLabel.lines} transform="translate(648 {nameBaseline})" />
</g>

<style>
  .label {
    fill: none;
    stroke: #d9cda6;
    stroke-width: 5;
    stroke-linecap: round;
    stroke-linejoin: round;
  }
</style>
