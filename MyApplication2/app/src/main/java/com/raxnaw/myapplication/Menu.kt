package com.raxnaw.myapplication

import android.os.Bundle
import android.view.View
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import android.content.Intent

class Menu : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_menu)
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main)) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }
    }

    fun Login(view: View) {
        val intentL = Intent(this, MainActivity::class.java)
        startActivity(intentL)
    }

    fun Cpass(view: View) {
        val cpas = Intent(this, ChangePass::class.java)
        startActivity(cpas)
    }

    fun Order(view: View) {
        val Or = Intent(this, Order::class.java)
        startActivity(Or)
    }
}