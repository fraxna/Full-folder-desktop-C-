package com.raxnaw.myapplication

import android.os.Bundle
import android.widget.Button
import android.widget.EditText
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import androidx.lifecycle.lifecycleScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.net.HttpURLConnection
import java.net.URL
import android.content.Intent

class MainActivity : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_main)

        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main)) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }

        val tEmail = findViewById<EditText>(R.id.Email)
        val tPassword = findViewById<EditText>(R.id.Password)
        val bLogin = findViewById<Button>(R.id.btnLogin)

        bLogin.setOnClickListener {
            val email = tEmail.text.toString()
            val password = tPassword.text.toString()

            lifecycleScope.launch(Dispatchers.IO) {
                try {
                    val url = URL("http://192.168.137.1:5000/api/AuthLogin/LoginMem")
                    val connection = url.openConnection() as HttpURLConnection
                    connection.requestMethod = "POST"
                    connection.setRequestProperty("Content-Type", "application/json")
                    connection.doOutput = true

                    val jsonInput = """
                        {
                          "email": "$email",
                          "password": "$password"
                        }
                    """.trimIndent()

                    connection.outputStream.use { os ->
                        os.write(jsonInput.toByteArray(Charsets.UTF_8))
                    }

                    val responseCode = connection.responseCode
                    val response = if (responseCode == HttpURLConnection.HTTP_OK) {
                        connection.inputStream.bufferedReader().readText()
                    } else {
                        connection.errorStream?.bufferedReader()?.readText() ?: "Unknown error"
                    }

                    withContext(Dispatchers.Main) {
                        if (responseCode == HttpURLConnection.HTTP_OK) {
                            Toast.makeText(this@MainActivity, "Login sukses: $response", Toast.LENGTH_LONG).show()
                            val kemenu = Intent(this@MainActivity, Menu::class.java)
                            startActivity(kemenu)
                        } else {
                            Toast.makeText(this@MainActivity, "Login gagal: $response", Toast.LENGTH_LONG).show()
                        }
                    }
                } catch (e: Exception) {
                    withContext(Dispatchers.Main) {
                        Toast.makeText(this@MainActivity, "Error: ${e.message}", Toast.LENGTH_LONG).show()
                    }
                }
            }
        }
    }
}