
import { useState } from 'react'
import './Request.css'

function handleTab(event) {
  if (event.key === 'Tab') {
    event.preventDefault()

    const textarea = event.target
    const start = textarea.selectionStart
    const end = textarea.selectionEnd

    const value = textarea.value
    const newValue =
      value.substring(0, start) + '  ' + value.substring(end)

    textarea.value = newValue
    textarea.selectionStart = textarea.selectionEnd = start + 2

    textarea.dispatchEvent(new Event('input', { bubbles: true }))
  }
}

function Request({ onResponse, onRequestSent }) {
  const [method, setMethod] = useState('GET')
  const [url, setUrl] = useState('')
  const [headers, setHeaders] = useState('')
  const [body, setBody] = useState('')
  const [activeTab, setActiveTab] = useState('Headers')

  async function sendRequest() {
    const request = {
      url,
      method,
      headers: headers ? JSON.parse(headers) : {},
      body: body || null
    }

    const response = await fetch('https://localhost:7094/api/requests', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(request)
    })

    const data = await response.json()

    onResponse(data)
    onRequestSent()
  }

  return (
    <section className="request-section">
      <h2>Request</h2>

      <div className="request-url">
        <select
          value={method}
          onChange={(event) => setMethod(event.target.value)}
        >
          <option>GET</option>
          <option>POST</option>
          <option>PUT</option>
          <option>PATCH</option>
          <option>DELETE</option>
        </select>

        <input
          type="text"
          placeholder="Enter request URL"
          value={url}
          onChange={(event) => setUrl(event.target.value)}
        />

        <button type="button" onClick={sendRequest}>Send</button>
      </div>

      <div className="request-tabs">
        {['Headers', 'Body'].map((tab) => (
          <button
            key={tab}
            type="button"
            className={`tab-button ${activeTab === tab ? 'active' : ''}`}
            onClick={() => setActiveTab(tab)}
          >
            {tab}
          </button>
        ))}
      </div>

      {activeTab === 'Headers' && (
        <div className="editor-section">
          <h3>Headers</h3>
          <textarea
            placeholder={'{\n  "Accept": "application/json"\n}'}
            spellCheck="false"
            value={headers}
            onChange={(event) => setHeaders(event.target.value)}
            onKeyDown={handleTab}
          />
        </div>
      )}

      {activeTab === 'Body' && (
        <div className="editor-section">
          <h3>Body</h3>
          <textarea
            placeholder={'{\n  \n}'}
            spellCheck="false"
            value={body}
            onChange={(event) => setBody(event.target.value)}
            onKeyDown={handleTab}
          />
        </div>
      )}
    </section>
  )
}

export default Request
