package com.guzond.game;

import android.Manifest;
import android.content.pm.PackageManager;
import android.graphics.Color;
import android.graphics.Typeface;
import android.os.Bundle;
import android.view.Gravity;
import android.view.View;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

import androidx.activity.ComponentActivity;
import androidx.camera.core.CameraSelector;
import androidx.camera.core.Preview;
import androidx.camera.lifecycle.ProcessCameraProvider;
import androidx.camera.view.PreviewView;
import androidx.core.app.ActivityCompat;
import androidx.core.content.ContextCompat;

import com.google.common.util.concurrent.ListenableFuture;

import java.util.concurrent.ExecutionException;

public final class MainActivity extends ComponentActivity {
    private static final int CAMERA_PERMISSION = 41;
    private static final int BG = Color.rgb(7, 11, 18);
    private static final int PANEL = Color.rgb(19, 29, 42);
    private static final int CYAN = Color.rgb(51, 224, 207);
    private FrameLayout root;
    private PreviewView previewView;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        getWindow().setStatusBarColor(BG);
        getWindow().setNavigationBarColor(BG);
        getWindow().getDecorView().setSystemUiVisibility(0);
        showHome();
    }

    private TextView text(String value, int size, int color) {
        TextView v = new TextView(this);
        v.setText(value);
        v.setTextSize(size);
        v.setTextColor(color);
        v.setGravity(Gravity.CENTER);
        v.setTypeface(Typeface.create("sans-serif", Typeface.NORMAL));
        v.setPadding(24, 12, 24, 12);
        return v;
    }

    private Button button(String label, boolean primary, Runnable action) {
        Button b = new Button(this);
        b.setText(label);
        b.setTextSize(15);
        b.setAllCaps(false);
        b.setTextColor(primary ? BG : Color.WHITE);
        b.setBackgroundTintList(android.content.res.ColorStateList.valueOf(primary ? CYAN : PANEL));
        b.setOnClickListener(v -> action.run());
        return b;
    }

    private LinearLayout page() {
        root = new FrameLayout(this);
        root.setBackgroundColor(BG);
        LinearLayout column = new LinearLayout(this);
        column.setOrientation(LinearLayout.VERTICAL);
        column.setGravity(Gravity.CENTER);
        column.setPadding(28, 32, 28, 32);
        root.addView(column, new FrameLayout.LayoutParams(-1, -1));
        setContentView(root);
        return column;
    }

    private void showHome() {
        LinearLayout layout = page();
        TextView brand = text("GUZOND", 42, CYAN);
        brand.setTypeface(Typeface.DEFAULT_BOLD);
        layout.addView(brand);
        layout.addView(text("ROOMS, REBUILT", 13, 0xFF91A6B8));
        View gap = new View(this);
        layout.addView(gap, new LinearLayout.LayoutParams(1, 54));
        layout.addView(text("Capture the space around you.\nExplore it from a new perspective.", 18, Color.WHITE));
        View gap2 = new View(this);
        layout.addView(gap2, new LinearLayout.LayoutParams(1, 42));
        layout.addView(button("Start Scan", true, this::requestCamera), new LinearLayout.LayoutParams(-1, 58));
        layout.addView(button("Settings", false, this::showSettings), new LinearLayout.LayoutParams(-1, 58));
        layout.addView(text("EARLY ACCESS  •  ANDROID", 11, 0xFF718496));
    }

    private void showSettings() {
        LinearLayout layout = page();
        layout.addView(text("SETTINGS", 30, CYAN));
        layout.addView(text("Camera preview uses your device camera.\nRoom mesh reconstruction and gameplay are not enabled in this build yet.", 16, Color.WHITE));
        layout.addView(button("Back", false, this::showHome), new LinearLayout.LayoutParams(-1, 56));
    }

    private void requestCamera() {
        if (ContextCompat.checkSelfPermission(this, Manifest.permission.CAMERA) == PackageManager.PERMISSION_GRANTED) {
            showCamera();
        } else {
            ActivityCompat.requestPermissions(this, new String[]{Manifest.permission.CAMERA}, CAMERA_PERMISSION);
        }
    }

    @Override public void onRequestPermissionsResult(int requestCode, String[] permissions, int[] grantResults) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults);
        if (requestCode == CAMERA_PERMISSION) {
            if (grantResults.length > 0 && grantResults[0] == PackageManager.PERMISSION_GRANTED) showCamera();
            else {
                Toast.makeText(this, "Camera permission is required to start a scan.", Toast.LENGTH_LONG).show();
                showHome();
            }
        }
    }

    private void showCamera() {
        root = new FrameLayout(this);
        root.setBackgroundColor(BG);
        previewView = new PreviewView(this);
        previewView.setScaleType(PreviewView.ScaleType.FILL_CENTER);
        root.addView(previewView, new FrameLayout.LayoutParams(-1, -1));
        LinearLayout overlay = new LinearLayout(this);
        overlay.setOrientation(LinearLayout.VERTICAL);
        overlay.setPadding(20, 36, 20, 28);
        overlay.setBackgroundColor(0x66000000);
        FrameLayout.LayoutParams overlayParams = new FrameLayout.LayoutParams(-1, -2, Gravity.TOP);
        root.addView(overlay, overlayParams);
        overlay.addView(text("ROOM SCAN", 25, CYAN));
        overlay.addView(text("Move slowly and capture every wall, floor and large object.", 14, Color.WHITE));
        LinearLayout bottom = new LinearLayout(this);
        bottom.setPadding(18, 12, 18, 18);
        bottom.setOrientation(LinearLayout.VERTICAL);
        bottom.setBackgroundColor(0x99000000);
        FrameLayout.LayoutParams bottomParams = new FrameLayout.LayoutParams(-1, -2, Gravity.BOTTOM);
        root.addView(bottom, bottomParams);
        bottom.addView(button("End Scan", true, this::showReview), new LinearLayout.LayoutParams(-1, 56));
        bottom.addView(button("Cancel", false, this::showHome), new LinearLayout.LayoutParams(-1, 52));
        setContentView(root);
        startCamera();
    }

    private void startCamera() {
        ListenableFuture<ProcessCameraProvider> future = ProcessCameraProvider.getInstance(this);
        future.addListener(() -> {
            try {
                ProcessCameraProvider provider = future.get();
                Preview preview = new Preview.Builder().build();
                preview.setSurfaceProvider(previewView.getSurfaceProvider());
                provider.unbindAll();
                provider.bindToLifecycle(this, CameraSelector.DEFAULT_BACK_CAMERA, preview);
            } catch (ExecutionException | InterruptedException | IllegalArgumentException e) {
                Toast.makeText(this, "Could not start camera: " + e.getMessage(), Toast.LENGTH_LONG).show();
                showHome();
            }
        }, ContextCompat.getMainExecutor(this));
    }

    private void showReview() {
        LinearLayout layout = page();
        layout.addView(text("SCAN REVIEW", 30, CYAN));
        layout.addView(text("Camera capture is working. This build does not yet reconstruct a 3D room mesh. A detailed rescan workflow will be added with ARCore depth integration.", 16, Color.WHITE));
        layout.addView(button("Scan Again", false, this::requestCamera), new LinearLayout.LayoutParams(-1, 56));
        layout.addView(button("Enter Room", true, this::showPrototype), new LinearLayout.LayoutParams(-1, 56));
    }

    private void showPrototype() {
        LinearLayout layout = page();
        layout.addView(text("ROOM MODE", 30, CYAN));
        layout.addView(text("The room viewer, collision mesh, virtual joystick and NPC navigation are not implemented yet.", 16, Color.WHITE));
        layout.addView(button("Back to Menu", false, this::showHome), new LinearLayout.LayoutParams(-1, 56));
    }
}
