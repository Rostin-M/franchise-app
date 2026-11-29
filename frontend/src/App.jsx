import { useState } from 'react'
import FranchisesPage from './pages/FranchisesPage'
import BranchesPage from './pages/BranchesPage'

export default function App() {
  const [franchise, setFranchise] = useState(null)
  return (
    <main>
      <h1>Franchise App</h1>
      {franchise ? (
        <BranchesPage franchise={franchise} onBack={() => setFranchise(null)} />
      ) : (
        <FranchisesPage onSelect={setFranchise} />
      )}
    </main>
  )
}