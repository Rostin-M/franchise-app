import { useState } from "react";
import FranchisesPage from "./pages/FranchisesPage";
import BranchesPage from "./pages/BranchesPage";
import ProductsPage from "./pages/ProductsPage";

export default function App() {
  const [franchise, setFranchise] = useState(null);
  const [branch, setBranch] = useState(null);

  let page = <FranchisesPage onSelect={setFranchise} />;
  if (franchise) {
    page = (
      <BranchesPage
        franchise={franchise}
        onSelect={setBranch}
        onBack={() => setFranchise(null)}
      />
    );
  }
  if (branch) {
    page = <ProductsPage branch={branch} onBack={() => setBranch(null)} />;
  }

  return (
    <main>
      <h1>Franchise App</h1>
      {page}
    </main>
  );
}
