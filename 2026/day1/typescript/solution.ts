import { readFileSync } from "node:fs";

const counts = new Map<number, number>();
for (const id of readFileSync("input.txt", "utf8").trim().split("\n").map(Number))
  counts.set(id, (counts.get(id) ?? 0) + 1);

const ids = [...counts].sort((a, b) => b[1] - a[1]).map(([id]) => id);
const product = (xs: number[]) => xs.reduce((a, b) => a * b);

console.log(product(ids.slice(0, 3)));
console.log(product(ids.slice(-3)));
