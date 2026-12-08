
import { useState } from 'react'
import './Response.css'

function Response({ response }) {
  const [activeTab, setActiveTab] = useState('Body')

  function formatBody(body) {
    if (!body) return ''

    try {
      return JSON.stringify(JSON.parse(body), null, 2)
    } catch {
      return body
    }
  }

  function isImage(body) {
    return body?.startsWith('data:image/')
  }

  if (!response) {
    return (
      <section className="response-section">
        <h2>Response</h2>

        <div className="response-content">
          <p>Response will appear here</p>
        </div>
      </section>
    )
  }

  const statusClass =
    response.statusCode >= 200 && response.statusCode < 300
      ? 'success'
      : response.statusCode >= 400
        ? 'error'
        : 'other'

  return (
    <section className="response-section">
      <h2>Response</h2>

      <div className="response-info">
        <span className={`status-badge ${statusClass}`}>
          {response.statusCode} {response.reasonPhrase}
        </span>

        <span className="response-duration">
          {response.durationMs} ms
        </span>
      </div>

      <div className="response-tabs">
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

      <div className="response-content">
        {activeTab === 'Headers' && (
          <pre>
            {JSON.stringify(response.headers, null, 2)}
          </pre>
        )}

        {activeTab === 'Body' && (
          isImage(response.body) ? (
            <img
              src={response.body}
              alt="API response"
              className="response-image"
            />
          ) : (
            <pre>
              {formatBody(response.body) || 'No response body'}
            </pre>
          )
        )}
      </div>
    </section>
  )
}

export default Response
