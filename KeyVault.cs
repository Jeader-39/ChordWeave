using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

internal static class KeyVault {
 internal static string Location(string dir){return Path.Combine(dir,"provider-keys.v1.dpapi");}
 internal static Dictionary<string,string> Read(string dir){
  byte[] blob;
  try{blob=File.ReadAllBytes(Location(dir));}
  catch(FileNotFoundException){return new Dictionary<string,string>();}
  var plain=ProtectedData.Unprotect(blob,null,DataProtectionScope.CurrentUser);
  try{
   var keys=new JavaScriptSerializer().Deserialize<Dictionary<string,string>>(Encoding.UTF8.GetString(plain));
   if(keys==null)throw new InvalidDataException();
   return keys;
  }finally{Array.Clear(plain,0,plain.Length);}
 }
 internal static void Update(string dir,Dictionary<string,object> changes,bool reset){
  var path=Location(dir);
  if(reset){File.Delete(path+".new");File.Delete(path);return;}
  var keys=Read(dir);
  foreach(var pair in changes){
   var key=(string)pair.Value;
   if(String.IsNullOrWhiteSpace(key))keys.Remove(pair.Key);
   else keys[pair.Key]=key.Trim();
  }
  if(keys.Count==0){File.Delete(path+".new");File.Delete(path);return;}
  var plain=Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(keys));
  try{
   var blob=ProtectedData.Protect(plain,null,DataProtectionScope.CurrentUser);
   File.WriteAllBytes(path+".new",blob);
   if(File.Exists(path))File.Replace(path+".new",path,null);else File.Move(path+".new",path);
  }finally{Array.Clear(plain,0,plain.Length);}
 }
}
