package games.coastrush.world;
import android.app.Activity;
import android.webkit.*;
import android.os.Bundle;
public class Game extends Activity {
 WebView game;
 public void onCreate(Bundle b){
  super.onCreate(b);
  game=new WebView(this);
  WebSettings s=game.getSettings();
  s.setJavaScriptEnabled(true);s.setDomStorageEnabled(true);
  s.setAllowFileAccess(false);s.setAllowContentAccess(false);
  s.setBlockNetworkLoads(true);
  setContentView(game);
  game.loadUrl("file:///android_asset/index.html");
 }
 public void onWindowFocusChanged(boolean focus){
  super.onWindowFocusChanged(focus);
  if(focus)getWindow().getDecorView().setSystemUiVisibility(5894);
 }
 protected void onPause(){
  game.evaluateJavascript("if(typeof mode!='undefined'&&mode==='run')menu('stop')",null);
  game.onPause();super.onPause();
 }
 protected void onResume(){super.onResume();game.onResume();}
 protected void onDestroy(){game.destroy();super.onDestroy();}
}
