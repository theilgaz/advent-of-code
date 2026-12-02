import { readFileSync } from "node:fs";

const program = [...readFileSync("input.txt", "utf8").trim()].map(c => "roygbv".indexOf(c));
const dist = (from: number, to: number) => (to - from + 5) % 6 + 1;

let pos = 0, part1 = 0;
for (const next of program) {
  part1 += dist(pos, next);
  pos = next;
}

const left = [0, 0, 0, 0, 0, 0];
for (const c of program) left[c]++;

pos = 0;
let part2 = 0;
for (const _ of program) {
  // same color is 6 away, the one behind it 5, and so on
  let next = pos;
  while (left[next] === 0) next = (next + 5) % 6;
  left[next]--;
  part2 += dist(pos, next);
  pos = next;
}

console.log(part1);
console.log(part2);
