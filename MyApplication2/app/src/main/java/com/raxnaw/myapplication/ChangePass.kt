package com.raxnaw.myapplication

import android.os.Bundle
import android.view.View
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import android.content.Intent
import android.widget.Button
import android.widget.EditText
import android.widget.Toast
import androidx.lifecycle.lifecycleScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL

class ChangePass : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_change_pass)
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main)) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }

        var Old = findViewById<EditText>(R.id.PwLama)
        var New = findViewById<EditText>(R.id.PwBaru)
        var Con = findViewById<EditText>(R.id.PwCon)
        var Save = findViewById<Button>(R.id.btSave)

        Save.setOnClickListener {
            var PwOld = Old.text.toString()
            var PwNew = New.text.toString()
            var PwCon = Con.text.toString()

            lifecycleScope.launch(Dispatchers.IO) {
                try {
                    val url = URL("http://192.168.137.1:5000/api/Cpass/Cpassword")
                    val connection = url.openConnection() as HttpURLConnection
                    connection.requestMethod = "POST"
                    connection.setRequestProperty("Content-Type", "application/json")
                    connection.doOutput = true

                    val jsonInput = """
                        {
                            "OldPass": "$PwOld",
                            "NewPass": "$PwNew",
                            "ConPass": "$PwCon"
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
                            val json = JSONObject(response)
                            val message = json.optString("message")
                            Toast.makeText(this@ChangePass, message, Toast.LENGTH_LONG).show()
                            val Login = Intent(this@ChangePass, MainActivity::class.java)
                            startActivity(Login)
                        } else {
                            val json = JSONObject(response)
                            val message = json.optString("message")
                            Toast.makeText(this@ChangePass, message, Toast.LENGTH_LONG).show()
                        }
                    }
                } catch (e: Exception) {
                    withContext(Dispatchers.Main) {
                        val message = "Eror At : " + e.message
                        Toast.makeText(this@ChangePass, message, Toast.LENGTH_LONG).show()
                    }
                }
            }
        }
    }

    fun Back(view: View) {
        val bc = Intent(this, Menu::class.java)
        startActivity(bc)
    }

    fun Frist(){

    }
}