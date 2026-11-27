
import './App.css'

import History from './components/History'
import Request from './components/Request'
import Response from './components/Response'

function App() {
  return (
    <div className="app">
      <header className="app-header">
        <h1>API Inspector</h1>
      </header>

      <div className="app-container">
        <History />

        <main className="main-content">
          <Request />
          <Response />
        </main>
      </div>
    </div>
  )
}

export default App
