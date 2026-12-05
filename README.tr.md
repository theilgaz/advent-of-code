# Advent of Code

*[English](README.md) · Türkçe*

[Advent of Code](https://adventofcode.com) çözümlerim ve her güne dair birkaç satır.

## Çözümler

| Yıl | Gün | C# | TypeScript | Rust |
|-----|-----|----|------------|------|
| 2026 | [1](2026/day1) | ✓ | ✓ | ✓ |
| 2026 | [2](2026/day2) | ✓ | ✓ | ✓ |
| 2026 | [3](2026/day3) | ✓ |   |   |
| 2026 | [4](2026/day4) | ✓ |   |   |
| 2026 | [5](2026/day5) | ✓ |   |   |

## Çalıştırma

Günün klasöründen:

```sh
dotnet run csharp/solution.cs
node typescript/solution.ts
rustc rust/solution.rs -o rust/solution && rust/solution
```

C# çözümleri ilk argüman olarak bir input dosyası da alabiliyor. Sorudaki örnekleri denemek için işe yarıyor.

---

## 2026

### 1. Gün

Bir sayı listesi, çoğu tekrar ediyor. Birinci kısım: en sık geçen üç sayıyı çarp. İkinci kısım: en az geçen üçünü. Her sayının kaç kere geçtiğini sayıp sıraladım, o kadar. Güzel bir ısınma turu.

### 2. Gün

Altı renkli, sadece ileri dönen bir çark ve uzun bir renk dizisi. Birinci kısım verilen sırayla dönmenin maliyetini topluyor. İkinci kısımda sırayı sen seçiyorsun, ben de her seferinde atabileceğim en uzun adımı attım. Açgözlü bir yöntem ama işe yaradı.

### 3. Gün

Ağaçlarla dolu bir harita. Dört köşesinde de ağaç olan kareleri say. Birinci kısım kolaydı: her ağaçtan başlayıp her boyutu denedim. İkinci kısımda kareler yamuk da durabiliyor. Bu yüzden her ağaç çiftini bir kenar kabul edip 90° döndürdüm ve diğer iki köşeye baktım. Her kare dört kere bulunuyor, sonunda dörde böldüm.

### 4. Gün

Yer yer okunmayan barkodlar ve talimatlarını durmadan tekrarlayan bir yazıcı. Soru, işe yarayan en kısa talimat listesi. 1, 2, 3… diye uzunlukları denedim, bilinen renklerle çelişmeyen ilk uzunlukta durdum. İkinci kısmın sürprizi: bütün dosya aslında tek bir dev barkodmuş. Satırları birleştir, aynı kodu çalıştır, bitti. Şimdiye kadarki en sevdiğim an.

### 5. Gün

Tuhaf butonları olan süslü bir mikrodalga: sona ekle, çarp, böl, rakam değiştir, sekizlik taban, geri sil. 0'dan hangi sayılara ulaşabilirsin? Birinci kısımda üç basış hakkı var, ben de her değere her butona üç tur boyunca bastım. İkinci kısımda istediğin kadar basabiliyorsun ama ekran en fazla dört basamak gösteriyor. Sadece yeni çıkan sayılarla devam edip yeni bir şey çıkmayana kadar bastım. Her buton kendi küçük sınıfı, dört basamak sınırını da mikrodalga kontrol ediyor.
