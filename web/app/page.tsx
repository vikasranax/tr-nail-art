import ThemeButton from "./theme-button";

type Design = { id: number; title: string; price: number; minutes: number; colors: string[] };

const sample: Design[] = [
  { id: 1, title: "Cherry Chrome", price: 799, minutes: 60, colors: ["#B8145F", "#FF7AB8"] },
  { id: 2, title: "Lavender Aura", price: 999, minutes: 75, colors: ["#6D3FD1", "#B9A1FF"] },
  { id: 3, title: "Midnight French", price: 699, minutes: 45, colors: ["#24141F", "#F8EEF6"] },
];

async function getDesigns(): Promise<Design[]> {
  const url = process.env.API_URL;
  if (!url) return sample;
  try {
    const res = await fetch(`${url}/api/v1/designs`, { cache: "no-store" });
    return res.ok ? await res.json() : sample;
  } catch {
    return sample;
  }
}

export default async function Home() {
  const designs = await getDesigns();
  return (
    <main>
      <ThemeButton />
      <h1>TR Nail Art</h1>
      <p>Pick your next look.</p>
      <div className="grid">
        {designs.map((d) => (
          <article key={d.id}>
            <div className="swatch" style={{ background: `linear-gradient(135deg, ${d.colors.join(", ")})` }} />
            <h2>{d.title}</h2>
            <p>₹{d.price}, {d.minutes} min</p>
          </article>
        ))}
      </div>
    </main>
  );
}
